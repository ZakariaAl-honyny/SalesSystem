namespace SalesSystem.Desktop.Screens.Sales.Forms
{
    partial class frmAddUpdateSalesInvoice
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
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
            toolTip1 = new ToolTip(components);
            btnAddLine = new Button();
            btnCancelLine = new Button();
            btnSaveDraft = new Button();
            btnPost = new Button();
            btnCancelInvoice = new Button();
            btnPrintA4 = new Button();
            btnPrintReceipt = new Button();
            chkPrintSummary = new CheckBox();
            btnClose = new Button();
            btnNew = new Button();
            btnPickInvoice = new Button();
            rbtnModeSale = new RadioButton();
            rbtnModeReturn = new RadioButton();
            btnEditRow = new Button();
            btnDeleteRow = new Button();
            btnRefreshCatalog = new Button();
            btnToggleGridEdit = new Button();
            lblDocMode = new Label();
            errorProvider = new ErrorProvider(components);
            tooltip = new ToolTip(components);
            txtNotes = new TextBox();
            txtBarcode = new TextBox();
            txtItemCode = new TextBox();
            lblProductName = new Label();
            cmbUnit = new ComboBox();
            txtQuantity = new TextBox();
            cmbUnitPrice = new ComboBox();
            lblLineTotal = new Label();
            txtLineDiscount = new TextBox();
            dtpLineExpiry = new DateTimePicker();
            cmbCashBox = new ComboBox();
            chkDefaultCashBox = new CheckBox();
            cmbDiscountType = new ComboBox();
            lblTafqitValue = new Label();
            lblAvailable = new Label();
            chkDefaultWarehouse = new CheckBox();
            liveTip = new ToolTip(components);
            lblNotes = new Label();
            lblCashBox = new Label();
            lblTafqitLabel = new Label();
            gbInvoiceInfo = new GroupBox();
            rbtnPaymentTypeCredit = new RadioButton();
            rbtnPaymentTypeCash = new RadioButton();
            rbtnPaymentTypeMixed = new RadioButton();
            lblCustomer = new Label();
            lblCustomerReq = new Label();
            tlpCustomerPicker = new TableLayoutPanel();
            txtSelectedCustomer = new TextBox();
            btnPickCustomer = new Button();
            lblWarehouse = new Label();
            lblWarehouseReq = new Label();
            cmbWarehouse = new ComboBox();
            lblPaymentType = new Label();
            lblInvoiceNoLabel = new Label();
            lblDate = new Label();
            txtInvoiceNo = new TextBox();
            dtpDate = new DateTimePicker();
            lblStatus = new Label();
            lblExpensesLabel = new Label();
            txtExpenses = new TextBox();
            gbEntry = new GroupBox();
            pnlEntry = new Panel();
            lblBarcodeLabel = new Label();
            lblItemCodeLabel = new Label();
            lblProductLabel = new Label();
            lblUnitLabel = new Label();
            lblQtyLabel = new Label();
            lblPriceLabel = new Label();
            lblDiscountLabel = new Label();
            lblLineExpiryLabel = new Label();
            lblTotalHeaderLabel = new Label();
            gbItems = new GroupBox();
            dgvItems = new DataGridView();
            colDelete = new DataGridViewImageColumn();
            colBarcode = new DataGridViewTextBoxColumn();
            colItemCode = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewComboBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colDiscount = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            colExpiry = new DataGridViewTextBoxColumn();
            colLineId = new DataGridViewTextBoxColumn();
            cmsGridContext = new ContextMenuStrip(components);
            tsmiEditRow = new ToolStripMenuItem();
            tsmiCancelEdit = new ToolStripMenuItem();
            tsmiDeleteRow = new ToolStripMenuItem();
            pnlItemActions = new Panel();
            flpItemActions = new FlowLayoutPanel();
            lblLockIndicator = new Label();
            gbTotals = new GroupBox();
            label1 = new Label();
            numInvoiceDiscount = new NumericUpDown();
            lblPaid = new Label();
            txtPaid = new SalesSystem.Desktop.Controls.Common.MoneyTextBox();
            lblQuickInfo = new Label();
            gbToolbar = new GroupBox();
            flpToolbar = new FlowLayoutPanel();
            lblMode = new Label();
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            gbInvoiceInfo.SuspendLayout();
            tlpCustomerPicker.SuspendLayout();
            gbEntry.SuspendLayout();
            pnlEntry.SuspendLayout();
            gbItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            cmsGridContext.SuspendLayout();
            pnlItemActions.SuspendLayout();
            flpItemActions.SuspendLayout();
            gbTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).BeginInit();
            gbToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 12000;
            toolTip1.InitialDelay = 250;
            toolTip1.ReshowDelay = 100;
            // 
            // btnAddLine
            // 
            btnAddLine.BackColor = Color.FromArgb(25, 135, 84);
            btnAddLine.FlatAppearance.BorderSize = 0;
            btnAddLine.FlatStyle = FlatStyle.Flat;
            btnAddLine.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddLine.ForeColor = Color.White;
            btnAddLine.Location = new Point(1714, 9);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(110, 36);
            btnAddLine.TabIndex = 0;
            btnAddLine.Text = "➕ إضافة";
            toolTip1.SetToolTip(btnAddLine, "إضافة الصنف المدخل إلى الجدول (Enter)");
            btnAddLine.UseVisualStyleBackColor = false;
            btnAddLine.Click += btnAddLine_Click;
            // 
            // btnCancelLine
            // 
            btnCancelLine.BackColor = Color.FromArgb(255, 193, 7);
            btnCancelLine.Enabled = false;
            btnCancelLine.FlatAppearance.BorderSize = 0;
            btnCancelLine.FlatStyle = FlatStyle.Flat;
            btnCancelLine.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelLine.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancelLine.Location = new Point(1098, 9);
            btnCancelLine.Name = "btnCancelLine";
            btnCancelLine.Size = new Size(197, 36);
            btnCancelLine.TabIndex = 3;
            btnCancelLine.Text = "✖ إلغاء التعديل";
            toolTip1.SetToolTip(btnCancelLine, "إلغاء وضع التعديل والعودة للإضافة (Esc)");
            btnCancelLine.UseVisualStyleBackColor = false;
            btnCancelLine.Click += btnCancelLine_Click;
            // 
            // btnSaveDraft
            // 
            btnSaveDraft.BackColor = Color.FromArgb(25, 135, 84);
            btnSaveDraft.FlatAppearance.BorderSize = 0;
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveDraft.ForeColor = Color.White;
            btnSaveDraft.Location = new Point(882, 3);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Size = new Size(199, 36);
            btnSaveDraft.TabIndex = 1;
            btnSaveDraft.Text = "💾 حفظ كمسودة";
            toolTip1.SetToolTip(btnSaveDraft, "حفظ كمسودة: يحفظ الفاتورة دون ترحيلها.\nلا يخصم من المخزون ولا يُرحّل أي قيد محاسبي،\nويمكن تعديلها أو إلغاؤها لاحقاً.");
            btnSaveDraft.UseVisualStyleBackColor = false;
            btnSaveDraft.Click += btnSaveDraft_Click;
            // 
            // btnPost
            // 
            btnPost.BackColor = Color.FromArgb(25, 135, 84);
            btnPost.FlatAppearance.BorderSize = 0;
            btnPost.FlatStyle = FlatStyle.Flat;
            btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(693, 3);
            btnPost.Name = "btnPost";
            btnPost.Size = new Size(183, 36);
            btnPost.TabIndex = 2;
            btnPost.Text = "✅ حفظ وترحيل (F4)";
            toolTip1.SetToolTip(btnPost, "حفظ وترحيل (F4): يحفظ الفاتورة ويُرحّلها فوراً.\nيخصم الكميات من المخزن ويُحدّث رصيد العميل، دون أي قيد محاسبي،\nوبعدها تُقفل الفاتورة نهائياً ولا يمكن تعديلها.");
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
            // 
            // btnCancelInvoice
            // 
            btnCancelInvoice.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelInvoice.FlatAppearance.BorderSize = 0;
            btnCancelInvoice.FlatStyle = FlatStyle.Flat;
            btnCancelInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelInvoice.ForeColor = Color.White;
            btnCancelInvoice.Location = new Point(122, 3);
            btnCancelInvoice.Name = "btnCancelInvoice";
            btnCancelInvoice.Size = new Size(204, 36);
            btnCancelInvoice.TabIndex = 6;
            btnCancelInvoice.Text = "🚫 إلغاء الفاتورة";
            toolTip1.SetToolTip(btnCancelInvoice, "إلغاء الفاتورة المرحّلة (تُعلَّم كملغاة ولا تُحذف)");
            btnCancelInvoice.UseVisualStyleBackColor = false;
            btnCancelInvoice.Click += btnCancelInvoice_Click;
            // 
            // btnPrintA4
            // 
            btnPrintA4.BackColor = Color.FromArgb(23, 162, 184);
            btnPrintA4.FlatAppearance.BorderSize = 0;
            btnPrintA4.FlatStyle = FlatStyle.Flat;
            btnPrintA4.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintA4.ForeColor = Color.White;
            btnPrintA4.Location = new Point(607, 3);
            btnPrintA4.Name = "btnPrintA4";
            btnPrintA4.Size = new Size(80, 36);
            btnPrintA4.TabIndex = 3;
            btnPrintA4.Text = "🖨 A4";
            toolTip1.SetToolTip(btnPrintA4, "معاينة/طباعة الفاتورة A4");
            btnPrintA4.UseVisualStyleBackColor = false;
            btnPrintA4.Click += btnPrintA4_Click;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.BackColor = Color.FromArgb(23, 162, 184);
            btnPrintReceipt.FlatAppearance.BorderSize = 0;
            btnPrintReceipt.FlatStyle = FlatStyle.Flat;
            btnPrintReceipt.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintReceipt.ForeColor = Color.White;
            btnPrintReceipt.Location = new Point(485, 3);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Size = new Size(116, 36);
            btnPrintReceipt.TabIndex = 4;
            btnPrintReceipt.Text = "\U0001f9fe إيصال";
            toolTip1.SetToolTip(btnPrintReceipt, "طباعة إيصال حراري");
            btnPrintReceipt.UseVisualStyleBackColor = false;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // chkPrintSummary
            // 
            chkPrintSummary.BackColor = Color.Transparent;
            chkPrintSummary.CheckAlign = ContentAlignment.MiddleRight;
            chkPrintSummary.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkPrintSummary.ForeColor = Color.FromArgb(33, 37, 41);
            chkPrintSummary.Location = new Point(332, 3);
            chkPrintSummary.Name = "chkPrintSummary";
            chkPrintSummary.Size = new Size(147, 36);
            chkPrintSummary.TabIndex = 5;
            chkPrintSummary.Text = "طباعة فاتورة إجمالية";
            toolTip1.SetToolTip(chkPrintSummary, "طباعة نسخة إجمالية مختصرة (صنف/وحدة/كمية فقط)");
            chkPrintSummary.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(16, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 36);
            btnClose.TabIndex = 4;
            btnClose.Text = "✖ خروج";
            toolTip1.SetToolTip(btnClose, "إغلاق الشاشة بدون حفظ (Esc)");
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(13, 110, 253);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(1263, 3);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(184, 36);
            btnNew.TabIndex = 0;
            btnNew.Text = "➕ فاتورة جديدة";
            toolTip1.SetToolTip(btnNew, "فاتورة جديدة فارغة (F2)");
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnPickInvoice
            // 
            btnPickInvoice.BackColor = Color.FromArgb(23, 162, 184);
            btnPickInvoice.FlatAppearance.BorderSize = 0;
            btnPickInvoice.FlatStyle = FlatStyle.Flat;
            btnPickInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPickInvoice.ForeColor = Color.White;
            btnPickInvoice.Location = new Point(1087, 3);
            btnPickInvoice.Name = "btnPickInvoice";
            btnPickInvoice.Size = new Size(170, 36);
            btnPickInvoice.TabIndex = 23;
            btnPickInvoice.Text = "✅ اختيار فاتورة";
            toolTip1.SetToolTip(btnPickInvoice, "تعبئة المرتجع بسطور فاتورة بيع محفوظة");
            btnPickInvoice.UseVisualStyleBackColor = false;
            btnPickInvoice.Visible = false;
            btnPickInvoice.Click += btnPickInvoice_Click;
            // 
            // rbtnModeSale
            // 
            rbtnModeSale.AutoSize = true;
            rbtnModeSale.BackColor = Color.FromArgb(170, 220, 170);
            rbtnModeSale.Checked = true;
            rbtnModeSale.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbtnModeSale.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnModeSale.Location = new Point(1572, 9);
            rbtnModeSale.Margin = new Padding(2, 9, 2, 0);
            rbtnModeSale.Name = "rbtnModeSale";
            rbtnModeSale.Size = new Size(111, 28);
            rbtnModeSale.TabIndex = 21;
            rbtnModeSale.TabStop = true;
            rbtnModeSale.Text = "فاتورة بيع";
            toolTip1.SetToolTip(rbtnModeSale, "وضع المستند الحالي: فاتورة بيع");
            rbtnModeSale.UseVisualStyleBackColor = false;
            rbtnModeSale.CheckedChanged += DocumentMode_CheckedChanged;
            // 
            // rbtnModeReturn
            // 
            rbtnModeReturn.AutoSize = true;
            rbtnModeReturn.BackColor = Color.FromArgb(170, 220, 170);
            rbtnModeReturn.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbtnModeReturn.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnModeReturn.Location = new Point(1452, 9);
            rbtnModeReturn.Margin = new Padding(2, 9, 2, 0);
            rbtnModeReturn.Name = "rbtnModeReturn";
            rbtnModeReturn.Size = new Size(116, 28);
            rbtnModeReturn.TabIndex = 22;
            rbtnModeReturn.Text = "مرتجع بيع";
            toolTip1.SetToolTip(rbtnModeReturn, "وضع المستند: مرتجع بيع — يبدأ مستنداً جديداً");
            rbtnModeReturn.UseVisualStyleBackColor = false;
            rbtnModeReturn.CheckedChanged += DocumentMode_CheckedChanged;
            // 
            // btnEditRow
            // 
            btnEditRow.BackColor = Color.FromArgb(255, 193, 7);
            btnEditRow.FlatAppearance.BorderSize = 0;
            btnEditRow.FlatStyle = FlatStyle.Flat;
            btnEditRow.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditRow.ForeColor = Color.FromArgb(30, 41, 59);
            btnEditRow.Location = new Point(1598, 9);
            btnEditRow.Name = "btnEditRow";
            btnEditRow.Size = new Size(110, 36);
            btnEditRow.TabIndex = 1;
            btnEditRow.Text = "✏ تعديل";
            toolTip1.SetToolTip(btnEditRow, "تعديل السطر المحدد في لوحة الإدخال");
            btnEditRow.UseVisualStyleBackColor = false;
            btnEditRow.Click += btnEditRow_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteRow.FlatAppearance.BorderSize = 0;
            btnDeleteRow.FlatStyle = FlatStyle.Flat;
            btnDeleteRow.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteRow.ForeColor = Color.White;
            btnDeleteRow.Location = new Point(1482, 9);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(110, 36);
            btnDeleteRow.TabIndex = 2;
            btnDeleteRow.Text = "🗑 حذف";
            toolTip1.SetToolTip(btnDeleteRow, "حذف السطر المحدد (Delete)");
            btnDeleteRow.UseVisualStyleBackColor = false;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // btnRefreshCatalog
            // 
            btnRefreshCatalog.BackColor = Color.FromArgb(23, 162, 184);
            btnRefreshCatalog.FlatAppearance.BorderSize = 0;
            btnRefreshCatalog.FlatStyle = FlatStyle.Flat;
            btnRefreshCatalog.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefreshCatalog.ForeColor = Color.White;
            btnRefreshCatalog.Location = new Point(1301, 9);
            btnRefreshCatalog.Name = "btnRefreshCatalog";
            btnRefreshCatalog.Size = new Size(175, 36);
            btnRefreshCatalog.TabIndex = 7;
            btnRefreshCatalog.Text = "🔄 تحديث بيانات الأصناف";
            toolTip1.SetToolTip(btnRefreshCatalog, "إعادة تحميل بيانات الأصناف والوحدات والأسعار والأرصدة (F5)");
            btnRefreshCatalog.UseVisualStyleBackColor = false;
            btnRefreshCatalog.Click += btnRefreshCatalog_Click;
            // 
            // btnToggleGridEdit
            // 
            btnToggleGridEdit.BackColor = Color.FromArgb(23, 162, 184);
            btnToggleGridEdit.FlatAppearance.BorderSize = 0;
            btnToggleGridEdit.FlatStyle = FlatStyle.Flat;
            btnToggleGridEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToggleGridEdit.ForeColor = Color.White;
            btnToggleGridEdit.Location = new Point(787, 9);
            btnToggleGridEdit.Name = "btnToggleGridEdit";
            btnToggleGridEdit.Size = new Size(305, 36);
            btnToggleGridEdit.TabIndex = 9;
            btnToggleGridEdit.Text = "🔒 إيقاف التعديل داخل الشبكة";
            toolTip1.SetToolTip(btnToggleGridEdit, "منع/السماح بالتحرير المباشر لخلايا شبكة الأصناف");
            btnToggleGridEdit.UseVisualStyleBackColor = false;
            btnToggleGridEdit.Click += btnToggleGridEdit_Click;
            // 
            // lblDocMode
            // 
            lblDocMode.AutoSize = true;
            lblDocMode.BackColor = Color.Transparent;
            lblDocMode.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDocMode.ForeColor = Color.FromArgb(14, 82, 52);
            lblDocMode.Location = new Point(1687, 10);
            lblDocMode.Margin = new Padding(8, 10, 2, 0);
            lblDocMode.Name = "lblDocMode";
            lblDocMode.Size = new Size(132, 24);
            lblDocMode.TabIndex = 20;
            lblDocMode.Text = "نوع المستند:";
            lblDocMode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // tooltip
            // 
            tooltip.IsBalloon = true;
            tooltip.ToolTipIcon = ToolTipIcon.Info;
            tooltip.ToolTipTitle = "مساعدة";
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.White;
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNotes.Location = new Point(350, 112);
            txtNotes.MaxLength = 500;
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "ملاحظات...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(1230, 52);
            txtNotes.TabIndex = 14;
            tooltip.SetToolTip(txtNotes, "إدخال ملاحظات إضافية على الفاتورة");
            txtNotes.Validating += _ValidateEmptyTextBox;
            // 
            // txtBarcode
            // 
            txtBarcode.BackColor = Color.White;
            txtBarcode.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBarcode.Location = new Point(1413, 33);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(260, 34);
            txtBarcode.TabIndex = 7;
            txtBarcode.TextAlign = HorizontalAlignment.Center;
            tooltip.SetToolTip(txtBarcode, "مسح الباركود أو إدخال كود المنتج");
            // 
            // txtItemCode
            // 
            txtItemCode.BackColor = Color.White;
            txtItemCode.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtItemCode.Location = new Point(1299, 31);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.ReadOnly = true;
            txtItemCode.Size = new Size(104, 34);
            txtItemCode.TabIndex = 14;
            txtItemCode.TabStop = false;
            txtItemCode.TextAlign = HorizontalAlignment.Center;
            tooltip.SetToolTip(txtItemCode, "رقم الصنف (رقم المنتج)");
            // 
            // lblProductName
            // 
            lblProductName.BackColor = Color.White;
            lblProductName.BorderStyle = BorderStyle.FixedSingle;
            lblProductName.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductName.Location = new Point(1019, 32);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(270, 34);
            lblProductName.TabIndex = 8;
            lblProductName.TextAlign = ContentAlignment.MiddleCenter;
            tooltip.SetToolTip(lblProductName, "اسم المنتج المحدد");
            // 
            // cmbUnit
            // 
            cmbUnit.BackColor = Color.White;
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.FlatStyle = FlatStyle.Flat;
            cmbUnit.Font = new Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbUnit.Location = new Point(875, 32);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(134, 35);
            cmbUnit.TabIndex = 9;
            tooltip.SetToolTip(cmbUnit, "اختيار وحدة القياس");
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.White;
            txtQuantity.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(749, 31);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(116, 34);
            txtQuantity.TabIndex = 10;
            txtQuantity.Text = "1";
            txtQuantity.TextAlign = HorizontalAlignment.Center;
            tooltip.SetToolTip(txtQuantity, "الكمية المطلوبة");
            // 
            // cmbUnitPrice
            // 
            cmbUnitPrice.BackColor = Color.White;
            cmbUnitPrice.FlatStyle = FlatStyle.Flat;
            cmbUnitPrice.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbUnitPrice.FormattingEnabled = true;
            cmbUnitPrice.Location = new Point(623, 31);
            cmbUnitPrice.Name = "cmbUnitPrice";
            cmbUnitPrice.Size = new Size(116, 35);
            cmbUnitPrice.TabIndex = 11;
            cmbUnitPrice.Text = "0.00";
            tooltip.SetToolTip(cmbUnitPrice, "سعر الوحدة — الأعلى سعر التجزئة والأصغر سعر الجملة (اختر من القائمة أو اكتب الرقم)");
            // 
            // lblLineTotal
            // 
            lblLineTotal.BackColor = Color.White;
            lblLineTotal.BorderStyle = BorderStyle.FixedSingle;
            lblLineTotal.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLineTotal.ForeColor = Color.FromArgb(33, 37, 41);
            lblLineTotal.Location = new Point(152, 31);
            lblLineTotal.Name = "lblLineTotal";
            lblLineTotal.Size = new Size(142, 34);
            lblLineTotal.TabIndex = 13;
            lblLineTotal.Text = "0.00";
            lblLineTotal.TextAlign = ContentAlignment.MiddleCenter;
            tooltip.SetToolTip(lblLineTotal, "إجمالي سعر هذا الصنف");
            // 
            // txtLineDiscount
            // 
            txtLineDiscount.BackColor = Color.White;
            txtLineDiscount.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLineDiscount.Location = new Point(507, 31);
            txtLineDiscount.Name = "txtLineDiscount";
            txtLineDiscount.Size = new Size(106, 34);
            txtLineDiscount.TabIndex = 12;
            txtLineDiscount.Text = "0";
            txtLineDiscount.TextAlign = HorizontalAlignment.Center;
            tooltip.SetToolTip(txtLineDiscount, "الخصم المسموح به للصنف (مبلغ ثابت)");
            // 
            // dtpLineExpiry
            // 
            dtpLineExpiry.BackColor = Color.White;
            dtpLineExpiry.CalendarMonthBackground = Color.White;
            dtpLineExpiry.CustomFormat = "yyyy/MM/dd";
            dtpLineExpiry.Enabled = false;
            dtpLineExpiry.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpLineExpiry.Format = DateTimePickerFormat.Custom;
            dtpLineExpiry.Location = new Point(300, 33);
            dtpLineExpiry.Name = "dtpLineExpiry";
            dtpLineExpiry.Size = new Size(197, 32);
            dtpLineExpiry.TabIndex = 13;
            tooltip.SetToolTip(dtpLineExpiry, "تاريخ انتهاء صلاحية السطر — يُفعَّل تلقائياً للصنف المسجّل «ينتهي؟ = نعم»");
            // 
            // cmbCashBox
            // 
            cmbCashBox.BackColor = Color.White;
            cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCashBox.FlatStyle = FlatStyle.Flat;
            cmbCashBox.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCashBox.Location = new Point(205, 31);
            cmbCashBox.Name = "cmbCashBox";
            cmbCashBox.Size = new Size(230, 32);
            cmbCashBox.TabIndex = 18;
            tooltip.SetToolTip(cmbCashBox, "الصندوق الذي تُقبض فيه نقدية الفاتورة");
            // 
            // chkDefaultCashBox
            // 
            chkDefaultCashBox.AutoSize = true;
            chkDefaultCashBox.BackColor = Color.FromArgb(170, 220, 170);
            chkDefaultCashBox.Cursor = Cursors.Hand;
            chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            chkDefaultCashBox.ForeColor = Color.FromArgb(14, 82, 52);
            chkDefaultCashBox.Location = new Point(264, 69);
            chkDefaultCashBox.Name = "chkDefaultCashBox";
            chkDefaultCashBox.Size = new Size(112, 26);
            chkDefaultCashBox.TabIndex = 20;
            chkDefaultCashBox.Text = "افتراضي";
            tooltip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
            chkDefaultCashBox.UseVisualStyleBackColor = false;
            // 
            // cmbDiscountType
            // 
            cmbDiscountType.BackColor = Color.White;
            cmbDiscountType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscountType.FlatStyle = FlatStyle.Flat;
            cmbDiscountType.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDiscountType.Items.AddRange(new object[] { "مبلغ", "نسبة" });
            cmbDiscountType.Location = new Point(1110, 27);
            cmbDiscountType.Name = "cmbDiscountType";
            cmbDiscountType.Size = new Size(205, 32);
            cmbDiscountType.TabIndex = 6;
            tooltip.SetToolTip(cmbDiscountType, "نوع الخصم: مبلغ ثابت أو نسبة من الإجمالي");
            // 
            // lblTafqitValue
            // 
            lblTafqitValue.BackColor = Color.White;
            lblTafqitValue.BorderStyle = BorderStyle.FixedSingle;
            lblTafqitValue.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTafqitValue.ForeColor = Color.FromArgb(33, 37, 41);
            lblTafqitValue.Location = new Point(143, 45);
            lblTafqitValue.Name = "lblTafqitValue";
            lblTafqitValue.Padding = new Padding(4);
            lblTafqitValue.Size = new Size(380, 56);
            lblTafqitValue.TabIndex = 12;
            lblTafqitValue.TextAlign = ContentAlignment.MiddleCenter;
            tooltip.SetToolTip(lblTafqitValue, "إجمالي الفاتورة كتابةً (تفقيط)");
            // 
            // lblAvailable
            // 
            lblAvailable.BackColor = Color.White;
            lblAvailable.BorderStyle = BorderStyle.FixedSingle;
            lblAvailable.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailable.ForeColor = Color.FromArgb(33, 37, 41);
            lblAvailable.Location = new Point(483, 66);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Padding = new Padding(4, 0, 4, 0);
            lblAvailable.Size = new Size(760, 26);
            lblAvailable.TabIndex = 13;
            lblAvailable.Text = "المتاح: —";
            lblAvailable.TextAlign = ContentAlignment.MiddleCenter;
            tooltip.SetToolTip(lblAvailable, "الكمية المتاحة في المستودع للوحدة المختارة");
            // 
            // chkDefaultWarehouse
            // 
            chkDefaultWarehouse.AutoSize = true;
            chkDefaultWarehouse.BackColor = Color.FromArgb(170, 220, 170);
            chkDefaultWarehouse.Cursor = Cursors.Hand;
            chkDefaultWarehouse.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            chkDefaultWarehouse.ForeColor = Color.FromArgb(14, 82, 52);
            chkDefaultWarehouse.Location = new Point(800, 79);
            chkDefaultWarehouse.Name = "chkDefaultWarehouse";
            chkDefaultWarehouse.Size = new Size(112, 26);
            chkDefaultWarehouse.TabIndex = 19;
            chkDefaultWarehouse.Text = "افتراضي";
            tooltip.SetToolTip(chkDefaultWarehouse, "استخدام المخزن الافتراضي المحفوظ في إعدادات النظام");
            chkDefaultWarehouse.UseVisualStyleBackColor = false;
            // 
            // liveTip
            // 
            liveTip.AutoPopDelay = 4000;
            liveTip.InitialDelay = 100;
            liveTip.ReshowDelay = 50;
            liveTip.ShowAlways = true;
            // 
            // lblNotes
            // 
            lblNotes.BackColor = Color.Transparent;
            lblNotes.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.FromArgb(33, 37, 41);
            lblNotes.Location = new Point(1590, 118);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(64, 24);
            lblNotes.TabIndex = 15;
            lblNotes.Text = "ملاحظات:";
            lblNotes.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCashBox
            // 
            lblCashBox.AutoSize = true;
            lblCashBox.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashBox.ForeColor = Color.FromArgb(33, 37, 41);
            lblCashBox.Location = new Point(445, 33);
            lblCashBox.Name = "lblCashBox";
            lblCashBox.Size = new Size(101, 24);
            lblCashBox.TabIndex = 17;
            lblCashBox.Text = "الصندوق:";
            lblCashBox.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTafqitLabel
            // 
            lblTafqitLabel.AutoSize = true;
            lblTafqitLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTafqitLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblTafqitLabel.Location = new Point(538, 62);
            lblTafqitLabel.Name = "lblTafqitLabel";
            lblTafqitLabel.Size = new Size(79, 22);
            lblTafqitLabel.TabIndex = 11;
            lblTafqitLabel.Text = "التفقيط:";
            lblTafqitLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // gbInvoiceInfo
            // 
            gbInvoiceInfo.BackColor = Color.FromArgb(170, 220, 170);
            gbInvoiceInfo.Controls.Add(rbtnPaymentTypeCredit);
            gbInvoiceInfo.Controls.Add(rbtnPaymentTypeCash);
            gbInvoiceInfo.Controls.Add(rbtnPaymentTypeMixed);
            gbInvoiceInfo.Controls.Add(lblCustomer);
            gbInvoiceInfo.Controls.Add(lblCustomerReq);
            gbInvoiceInfo.Controls.Add(tlpCustomerPicker);
            gbInvoiceInfo.Controls.Add(lblWarehouse);
            gbInvoiceInfo.Controls.Add(lblWarehouseReq);
            gbInvoiceInfo.Controls.Add(cmbWarehouse);
            gbInvoiceInfo.Controls.Add(chkDefaultWarehouse);
            gbInvoiceInfo.Controls.Add(lblCashBox);
            gbInvoiceInfo.Controls.Add(cmbCashBox);
            gbInvoiceInfo.Controls.Add(chkDefaultCashBox);
            gbInvoiceInfo.Controls.Add(lblPaymentType);
            gbInvoiceInfo.Controls.Add(lblInvoiceNoLabel);
            gbInvoiceInfo.Controls.Add(lblDate);
            gbInvoiceInfo.Controls.Add(txtInvoiceNo);
            gbInvoiceInfo.Controls.Add(dtpDate);
            gbInvoiceInfo.Controls.Add(lblStatus);
            gbInvoiceInfo.Controls.Add(txtNotes);
            gbInvoiceInfo.Controls.Add(lblNotes);
            gbInvoiceInfo.Dock = DockStyle.Top;
            gbInvoiceInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInvoiceInfo.ForeColor = Color.FromArgb(33, 37, 41);
            gbInvoiceInfo.Location = new Point(0, 122);
            gbInvoiceInfo.Name = "gbInvoiceInfo";
            gbInvoiceInfo.Size = new Size(1845, 175);
            gbInvoiceInfo.TabIndex = 0;
            gbInvoiceInfo.TabStop = false;
            gbInvoiceInfo.Text = "بيانات الفاتورة";
            // 
            // rbtnPaymentTypeCredit
            // 
            rbtnPaymentTypeCredit.AutoSize = true;
            rbtnPaymentTypeCredit.BackColor = Color.FromArgb(170, 220, 170);
            rbtnPaymentTypeCredit.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnPaymentTypeCredit.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnPaymentTypeCredit.Location = new Point(643, 33);
            rbtnPaymentTypeCredit.Name = "rbtnPaymentTypeCredit";
            rbtnPaymentTypeCredit.Size = new Size(72, 28);
            rbtnPaymentTypeCredit.TabIndex = 16;
            rbtnPaymentTypeCredit.Text = "آجل";
            rbtnPaymentTypeCredit.UseVisualStyleBackColor = false;
            // 
            // rbtnPaymentTypeCash
            // 
            rbtnPaymentTypeCash.AutoSize = true;
            rbtnPaymentTypeCash.BackColor = Color.FromArgb(170, 220, 170);
            rbtnPaymentTypeCash.Checked = true;
            rbtnPaymentTypeCash.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnPaymentTypeCash.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnPaymentTypeCash.Location = new Point(721, 32);
            rbtnPaymentTypeCash.Name = "rbtnPaymentTypeCash";
            rbtnPaymentTypeCash.Size = new Size(65, 28);
            rbtnPaymentTypeCash.TabIndex = 15;
            rbtnPaymentTypeCash.TabStop = true;
            rbtnPaymentTypeCash.Text = "نقد";
            rbtnPaymentTypeCash.UseVisualStyleBackColor = false;
            // 
            // rbtnPaymentTypeMixed
            // 
            rbtnPaymentTypeMixed.AutoSize = true;
            rbtnPaymentTypeMixed.BackColor = Color.FromArgb(170, 220, 170);
            rbtnPaymentTypeMixed.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnPaymentTypeMixed.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnPaymentTypeMixed.Location = new Point(542, 34);
            rbtnPaymentTypeMixed.Name = "rbtnPaymentTypeMixed";
            rbtnPaymentTypeMixed.Size = new Size(95, 28);
            rbtnPaymentTypeMixed.TabIndex = 17;
            rbtnPaymentTypeMixed.TabStop = true;
            rbtnPaymentTypeMixed.Text = "مختلط";
            rbtnPaymentTypeMixed.UseVisualStyleBackColor = false;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomer.ForeColor = Color.FromArgb(33, 37, 41);
            lblCustomer.Location = new Point(1524, 78);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(79, 24);
            lblCustomer.TabIndex = 5;
            lblCustomer.Text = "العميل:";
            lblCustomer.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCustomerReq
            // 
            lblCustomerReq.AutoSize = true;
            lblCustomerReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblCustomerReq.ForeColor = System.Drawing.Color.Red;
            lblCustomerReq.Location = new Point(1506, 78);
            lblCustomerReq.Name = "lblCustomerReq";
            lblCustomerReq.Size = new Size(23, 24);
            lblCustomerReq.TabIndex = 20;
            lblCustomerReq.Text = "*";
            // 
            // tlpCustomerPicker
            // 
            tlpCustomerPicker.ColumnCount = 2;
            tlpCustomerPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCustomerPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlpCustomerPicker.Controls.Add(txtSelectedCustomer, 0, 0);
            tlpCustomerPicker.Controls.Add(btnPickCustomer, 1, 0);
            tlpCustomerPicker.Location = new Point(1248, 75);
            tlpCustomerPicker.Margin = new Padding(0);
            tlpCustomerPicker.Name = "tlpCustomerPicker";
            tlpCustomerPicker.RowCount = 1;
            tlpCustomerPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCustomerPicker.Size = new Size(270, 32);
            tlpCustomerPicker.TabIndex = 6;
            // 
            // txtSelectedCustomer
            // 
            txtSelectedCustomer.BackColor = Color.White;
            txtSelectedCustomer.BorderStyle = BorderStyle.FixedSingle;
            txtSelectedCustomer.Dock = DockStyle.Fill;
            txtSelectedCustomer.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSelectedCustomer.ForeColor = Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            txtSelectedCustomer.Margin = new Padding(0);
            txtSelectedCustomer.Name = "txtSelectedCustomer";
            txtSelectedCustomer.PlaceholderText = "— اختر عميلاً —";
            txtSelectedCustomer.ReadOnly = true;
            txtSelectedCustomer.Size = new Size(145, 32);
            txtSelectedCustomer.TabIndex = 0;
            txtSelectedCustomer.TextAlign = HorizontalAlignment.Right;
            tooltip.SetToolTip(txtSelectedCustomer, "العميل المختار — البيع النقدي بلا اختيار يُسجَّل على «عميل نقدي» تلقائياً");
            // 
            // btnPickCustomer
            // 
            btnPickCustomer.BackColor = Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
            btnPickCustomer.Cursor = Cursors.Hand;
            btnPickCustomer.Dock = DockStyle.Fill;
            btnPickCustomer.FlatAppearance.BorderSize = 0;
            btnPickCustomer.FlatStyle = FlatStyle.Flat;
            btnPickCustomer.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPickCustomer.ForeColor = Color.White;
            btnPickCustomer.Margin = new Padding(0);
            btnPickCustomer.Name = "btnPickCustomer";
            btnPickCustomer.Size = new Size(125, 32);
            btnPickCustomer.TabIndex = 1;
            btnPickCustomer.Text = "✅ اختيار عميل";
            tooltip.SetToolTip(btnPickCustomer, "اختيار العميل من قائمة العملاء بالبحث");
            btnPickCustomer.UseVisualStyleBackColor = false;
            btnPickCustomer.Click += btnPickCustomer_Click;
            // 
            // lblWarehouse
            // 
            lblWarehouse.AutoSize = true;
            lblWarehouse.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
            lblWarehouse.Location = new Point(1130, 33);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(110, 24);
            lblWarehouse.TabIndex = 7;
            lblWarehouse.Text = "المستودع:";
            lblWarehouse.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblWarehouseReq
            // 
            lblWarehouseReq.AutoSize = true;
            lblWarehouseReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblWarehouseReq.ForeColor = System.Drawing.Color.Red;
            lblWarehouseReq.Location = new Point(1112, 33);
            lblWarehouseReq.Name = "lblWarehouseReq";
            lblWarehouseReq.Size = new Size(23, 24);
            lblWarehouseReq.TabIndex = 21;
            lblWarehouseReq.Text = "*";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.BackColor = Color.White;
            cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouse.FlatStyle = FlatStyle.Flat;
            cmbWarehouse.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbWarehouse.Location = new Point(915, 31);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(195, 32);
            cmbWarehouse.TabIndex = 8;
            // 
            // lblPaymentType
            // 
            lblPaymentType.AutoSize = true;
            lblPaymentType.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentType.ForeColor = Color.FromArgb(33, 37, 41);
            lblPaymentType.Location = new Point(792, 31);
            lblPaymentType.Name = "lblPaymentType";
            lblPaymentType.Size = new Size(105, 24);
            lblPaymentType.TabIndex = 9;
            lblPaymentType.Text = "نوع الدفع:";
            lblPaymentType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInvoiceNoLabel
            // 
            lblInvoiceNoLabel.AutoSize = true;
            lblInvoiceNoLabel.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInvoiceNoLabel.ForeColor = Color.FromArgb(33, 37, 41);
            lblInvoiceNoLabel.Location = new Point(1524, 38);
            lblInvoiceNoLabel.Name = "lblInvoiceNoLabel";
            lblInvoiceNoLabel.Size = new Size(127, 24);
            lblInvoiceNoLabel.TabIndex = 0;
            lblInvoiceNoLabel.Text = "رقم الفاتورة:";
            lblInvoiceNoLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(33, 37, 41);
            lblDate.Location = new Point(1130, 78);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(77, 24);
            lblDate.TabIndex = 2;
            lblDate.Text = "التاريخ:";
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.BackColor = Color.White;
            txtInvoiceNo.BorderStyle = BorderStyle.FixedSingle;
            txtInvoiceNo.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtInvoiceNo.ForeColor = Color.FromArgb(33, 37, 41);
            txtInvoiceNo.Location = new Point(1315, 32);
            txtInvoiceNo.MaxLength = 10;
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(200, 32);
            txtInvoiceNo.TabIndex = 1;
            // 
            // dtpDate
            // 
            dtpDate.BackColor = Color.White;
            dtpDate.CustomFormat = "yyyy/MM/dd";
            dtpDate.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(915, 75);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(195, 32);
            dtpDate.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.FromArgb(13, 110, 253);
            lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(706, 76);
            lblStatus.MinimumSize = new Size(80, 24);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(10, 4, 10, 4);
            lblStatus.Size = new Size(80, 32);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "جديد";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblExpensesLabel
            // 
            lblExpensesLabel.AutoSize = true;
            lblExpensesLabel.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpensesLabel.ForeColor = Color.FromArgb(33, 37, 41);
            lblExpensesLabel.Location = new Point(1321, 69);
            lblExpensesLabel.Name = "lblExpensesLabel";
            lblExpensesLabel.Size = new Size(107, 24);
            lblExpensesLabel.TabIndex = 5;
            lblExpensesLabel.Text = "المصاريف:";
            lblExpensesLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtExpenses
            // 
            txtExpenses.BackColor = Color.White;
            txtExpenses.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtExpenses.Location = new Point(926, 64);
            txtExpenses.Name = "txtExpenses";
            txtExpenses.Size = new Size(389, 32);
            txtExpenses.TabIndex = 6;
            txtExpenses.Text = "0.00";
            txtExpenses.TextAlign = HorizontalAlignment.Center;
            txtExpenses.TextChanged += OnCalculateTotals;
            // 
            // gbEntry
            // 
            gbEntry.BackColor = Color.FromArgb(170, 220, 170);
            gbEntry.Controls.Add(pnlEntry);
            gbEntry.Dock = DockStyle.Top;
            gbEntry.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbEntry.ForeColor = Color.FromArgb(33, 37, 41);
            gbEntry.Location = new Point(0, 297);
            gbEntry.Name = "gbEntry";
            gbEntry.Size = new Size(1845, 125);
            gbEntry.TabIndex = 15;
            gbEntry.TabStop = false;
            gbEntry.Text = "إضافة صنف";
            // 
            // pnlEntry
            // 
            pnlEntry.BackColor = Color.FromArgb(170, 220, 170);
            pnlEntry.BorderStyle = BorderStyle.FixedSingle;
            pnlEntry.Controls.Add(lblBarcodeLabel);
            pnlEntry.Controls.Add(lblItemCodeLabel);
            pnlEntry.Controls.Add(lblProductLabel);
            pnlEntry.Controls.Add(lblUnitLabel);
            pnlEntry.Controls.Add(lblQtyLabel);
            pnlEntry.Controls.Add(lblPriceLabel);
            pnlEntry.Controls.Add(lblDiscountLabel);
            pnlEntry.Controls.Add(lblLineExpiryLabel);
            pnlEntry.Controls.Add(lblTotalHeaderLabel);
            pnlEntry.Controls.Add(lblAvailable);
            pnlEntry.Controls.Add(txtBarcode);
            pnlEntry.Controls.Add(txtItemCode);
            pnlEntry.Controls.Add(lblProductName);
            pnlEntry.Controls.Add(cmbUnit);
            pnlEntry.Controls.Add(txtQuantity);
            pnlEntry.Controls.Add(cmbUnitPrice);
            pnlEntry.Controls.Add(txtLineDiscount);
            pnlEntry.Controls.Add(dtpLineExpiry);
            pnlEntry.Controls.Add(lblLineTotal);
            pnlEntry.Dock = DockStyle.Fill;
            pnlEntry.Location = new Point(3, 28);
            pnlEntry.Name = "pnlEntry";
            pnlEntry.Size = new Size(1839, 94);
            pnlEntry.TabIndex = 15;
            // 
            // lblBarcodeLabel
            // 
            lblBarcodeLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBarcodeLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblBarcodeLabel.Location = new Point(1413, 6);
            lblBarcodeLabel.Name = "lblBarcodeLabel";
            lblBarcodeLabel.Size = new Size(260, 22);
            lblBarcodeLabel.TabIndex = 0;
            lblBarcodeLabel.Text = "الباركود";
            lblBarcodeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblItemCodeLabel
            // 
            lblItemCodeLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblItemCodeLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblItemCodeLabel.Location = new Point(1299, 6);
            lblItemCodeLabel.Name = "lblItemCodeLabel";
            lblItemCodeLabel.Size = new Size(104, 22);
            lblItemCodeLabel.TabIndex = 1;
            lblItemCodeLabel.Text = "رقم الصنف";
            lblItemCodeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProductLabel
            // 
            lblProductLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblProductLabel.Location = new Point(1019, 6);
            lblProductLabel.Name = "lblProductLabel";
            lblProductLabel.Size = new Size(270, 22);
            lblProductLabel.TabIndex = 1;
            lblProductLabel.Text = "المنتج";
            lblProductLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUnitLabel
            // 
            lblUnitLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnitLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblUnitLabel.Location = new Point(875, 6);
            lblUnitLabel.Name = "lblUnitLabel";
            lblUnitLabel.Size = new Size(134, 22);
            lblUnitLabel.TabIndex = 2;
            lblUnitLabel.Text = "الوحدة";
            lblUnitLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQtyLabel
            // 
            lblQtyLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQtyLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblQtyLabel.Location = new Point(749, 6);
            lblQtyLabel.Name = "lblQtyLabel";
            lblQtyLabel.Size = new Size(116, 22);
            lblQtyLabel.TabIndex = 3;
            lblQtyLabel.Text = "الكمية";
            lblQtyLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPriceLabel
            // 
            lblPriceLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriceLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblPriceLabel.Location = new Point(623, 6);
            lblPriceLabel.Name = "lblPriceLabel";
            lblPriceLabel.Size = new Size(116, 22);
            lblPriceLabel.TabIndex = 4;
            lblPriceLabel.Text = "السعر";
            lblPriceLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDiscountLabel
            // 
            lblDiscountLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscountLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblDiscountLabel.Location = new Point(507, 6);
            lblDiscountLabel.Name = "lblDiscountLabel";
            lblDiscountLabel.Size = new Size(106, 22);
            lblDiscountLabel.TabIndex = 5;
            lblDiscountLabel.Text = "الخصم";
            lblDiscountLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLineExpiryLabel
            // 
            lblLineExpiryLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLineExpiryLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblLineExpiryLabel.Location = new Point(351, 6);
            lblLineExpiryLabel.Name = "lblLineExpiryLabel";
            lblLineExpiryLabel.Size = new Size(146, 22);
            lblLineExpiryLabel.TabIndex = 7;
            lblLineExpiryLabel.Text = "تاريخ الانتهاء";
            lblLineExpiryLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalHeaderLabel
            // 
            lblTotalHeaderLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalHeaderLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblTotalHeaderLabel.Location = new Point(152, 6);
            lblTotalHeaderLabel.Name = "lblTotalHeaderLabel";
            lblTotalHeaderLabel.Size = new Size(142, 22);
            lblTotalHeaderLabel.TabIndex = 6;
            lblTotalHeaderLabel.Text = "الإجمالي";
            lblTotalHeaderLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbItems
            // 
            gbItems.BackColor = Color.FromArgb(170, 220, 170);
            gbItems.Controls.Add(dgvItems);
            gbItems.Controls.Add(pnlItemActions);
            gbItems.Dock = DockStyle.Fill;
            gbItems.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbItems.ForeColor = Color.FromArgb(33, 37, 41);
            gbItems.Location = new Point(0, 422);
            gbItems.Name = "gbItems";
            gbItems.Size = new Size(1845, 319);
            gbItems.TabIndex = 16;
            gbItems.TabStop = false;
            gbItems.Text = "الأصناف";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AllowUserToResizeRows = false;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(245, 252, 245);
            dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle14;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle15.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle15.ForeColor = Color.White;
            dataGridViewCellStyle15.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle15.SelectionForeColor = Color.White;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
            dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            dgvItems.ColumnHeadersHeight = 45;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colDelete, colBarcode, colItemCode, colProductName, colUnit, colQuantity, colUnitPrice, colDiscount, colLineTotal, colExpiry, colLineId });
            dgvItems.ContextMenuStrip = cmsGridContext;
            dataGridViewCellStyle26.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle26.BackColor = Color.White;
            dataGridViewCellStyle26.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle26.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle26.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle26.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle26.WrapMode = DataGridViewTriState.False;
            dgvItems.DefaultCellStyle = dataGridViewCellStyle26;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.GridColor = Color.FromArgb(205, 225, 205);
            dgvItems.Location = new Point(3, 80);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 62;
            dgvItems.RowTemplate.Height = 32;
            dgvItems.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvItems.Size = new Size(1839, 236);
            dgvItems.TabIndex = 16;
            // 
            // colDelete
            // 
            colDelete.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDelete.HeaderText = "";
            colDelete.MinimumWidth = 8;
            colDelete.Name = "colDelete";
            colDelete.ReadOnly = true;
            colDelete.Width = 40;
            // 
            // colBarcode
            // 
            colBarcode.DataPropertyName = "Barcode";
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBarcode.DefaultCellStyle = dataGridViewCellStyle16;
            colBarcode.HeaderText = "الباركود";
            colBarcode.MinimumWidth = 8;
            colBarcode.Name = "colBarcode";
            // 
            // colItemCode
            // 
            colItemCode.DataPropertyName = "ProductId";
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colItemCode.DefaultCellStyle = dataGridViewCellStyle17;
            colItemCode.HeaderText = "رقم الصنف";
            colItemCode.MinimumWidth = 8;
            colItemCode.Name = "colItemCode";
            colItemCode.ReadOnly = true;
            // 
            // colProductName
            // 
            colProductName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProductName.DataPropertyName = "ProductName";
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colProductName.DefaultCellStyle = dataGridViewCellStyle18;
            colProductName.HeaderText = "المنتج";
            colProductName.MinimumWidth = 8;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            // 
            // colUnit
            // 
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUnit.DefaultCellStyle = dataGridViewCellStyle19;
            colUnit.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            colUnit.FlatStyle = FlatStyle.Flat;
            colUnit.HeaderText = "الوحدة";
            colUnit.MinimumWidth = 8;
            colUnit.Name = "colUnit";
            colUnit.Resizable = DataGridViewTriState.True;
            colUnit.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle20.Format = "N3";
            colQuantity.DefaultCellStyle = dataGridViewCellStyle20;
            colQuantity.HeaderText = "الكمية";
            colQuantity.MinimumWidth = 8;
            colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            colUnitPrice.DataPropertyName = "UnitPrice";
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.Format = "N2";
            colUnitPrice.DefaultCellStyle = dataGridViewCellStyle21;
            colUnitPrice.HeaderText = "السعر";
            colUnitPrice.MinimumWidth = 8;
            colUnitPrice.Name = "colUnitPrice";
            // 
            // colDiscount
            // 
            colDiscount.DataPropertyName = "DiscountAmount";
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle22.ForeColor = Color.FromArgb(220, 53, 69);
            dataGridViewCellStyle22.Format = "N2";
            colDiscount.DefaultCellStyle = dataGridViewCellStyle22;
            colDiscount.HeaderText = "الخصم";
            colDiscount.MinimumWidth = 8;
            colDiscount.Name = "colDiscount";
            // 
            // colLineTotal
            // 
            colLineTotal.DataPropertyName = "LineTotal";
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle23.Format = "N2";
            colLineTotal.DefaultCellStyle = dataGridViewCellStyle23;
            colLineTotal.HeaderText = "الإجمالي";
            colLineTotal.MinimumWidth = 8;
            colLineTotal.Name = "colLineTotal";
            colLineTotal.ReadOnly = true;
            // 
            // colExpiry
            // 
            colExpiry.DataPropertyName = "ExpiryDate";
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle24.ForeColor = Color.FromArgb(13, 110, 253);
            colExpiry.DefaultCellStyle = dataGridViewCellStyle24;
            colExpiry.HeaderText = "تاريخ الانتهاء";
            colExpiry.MinimumWidth = 8;
            colExpiry.Name = "colExpiry";
            // 
            // colLineId
            // 
            colLineId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colLineId.DataPropertyName = "LineId";
            dataGridViewCellStyle25.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLineId.DefaultCellStyle = dataGridViewCellStyle25;
            colLineId.HeaderText = "رقم السطر";
            colLineId.MinimumWidth = 60;
            colLineId.Name = "colLineId";
            colLineId.ReadOnly = true;
            colLineId.SortMode = DataGridViewColumnSortMode.NotSortable;
            colLineId.Width = 70;
            // 
            // cmsGridContext
            // 
            cmsGridContext.ImageScalingSize = new Size(24, 24);
            cmsGridContext.Items.AddRange(new ToolStripItem[] { tsmiEditRow, tsmiCancelEdit, tsmiDeleteRow });
            cmsGridContext.Name = "cmsGridContext";
            cmsGridContext.Size = new Size(213, 100);
            // 
            // tsmiEditRow
            // 
            tsmiEditRow.Name = "tsmiEditRow";
            tsmiEditRow.Size = new Size(212, 32);
            tsmiEditRow.Text = "✏️ تعديل السطر";
            // 
            // tsmiCancelEdit
            // 
            tsmiCancelEdit.Enabled = false;
            tsmiCancelEdit.Name = "tsmiCancelEdit";
            tsmiCancelEdit.Size = new Size(212, 32);
            tsmiCancelEdit.Text = "↩️ إلغاء التعديل";
            // 
            // tsmiDeleteRow
            // 
            tsmiDeleteRow.Name = "tsmiDeleteRow";
            tsmiDeleteRow.Size = new Size(212, 32);
            tsmiDeleteRow.Text = "🗑️ حذف السطر";
            // 
            // pnlItemActions
            // 
            pnlItemActions.BackColor = Color.FromArgb(170, 220, 170);
            pnlItemActions.Controls.Add(flpItemActions);
            pnlItemActions.Dock = DockStyle.Top;
            pnlItemActions.Location = new Point(3, 28);
            pnlItemActions.Name = "pnlItemActions";
            pnlItemActions.Size = new Size(1839, 52);
            pnlItemActions.TabIndex = 0;
            // 
            // flpItemActions
            // 
            flpItemActions.BackColor = Color.FromArgb(170, 220, 170);
            flpItemActions.Controls.Add(btnAddLine);
            flpItemActions.Controls.Add(btnEditRow);
            flpItemActions.Controls.Add(btnDeleteRow);
            flpItemActions.Controls.Add(btnRefreshCatalog);
            flpItemActions.Controls.Add(btnCancelLine);
            flpItemActions.Controls.Add(btnToggleGridEdit);
            flpItemActions.Controls.Add(lblLockIndicator);
            flpItemActions.Dock = DockStyle.Fill;
            flpItemActions.Location = new Point(0, 0);
            flpItemActions.Name = "flpItemActions";
            flpItemActions.Padding = new Padding(6);
            flpItemActions.Size = new Size(1839, 52);
            flpItemActions.TabIndex = 0;
            flpItemActions.WrapContents = false;
            // 
            // lblLockIndicator
            // 
            lblLockIndicator.BackColor = Color.FromArgb(170, 220, 170);
            lblLockIndicator.BorderStyle = BorderStyle.FixedSingle;
            lblLockIndicator.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLockIndicator.ForeColor = Color.FromArgb(14, 82, 52);
            lblLockIndicator.Location = new Point(585, 12);
            lblLockIndicator.Margin = new Padding(3, 6, 3, 3);
            lblLockIndicator.Name = "lblLockIndicator";
            lblLockIndicator.Size = new Size(196, 28);
            lblLockIndicator.TabIndex = 8;
            lblLockIndicator.Text = "✏ قابلة للتعديل";
            lblLockIndicator.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbTotals
            // 
            gbTotals.BackColor = Color.FromArgb(170, 220, 170);
            gbTotals.Controls.Add(label1);
            gbTotals.Controls.Add(numInvoiceDiscount);
            gbTotals.Controls.Add(cmbDiscountType);
            gbTotals.Controls.Add(lblExpensesLabel);
            gbTotals.Controls.Add(txtExpenses);
            gbTotals.Controls.Add(lblPaid);
            gbTotals.Controls.Add(txtPaid);
            gbTotals.Controls.Add(lblTafqitLabel);
            gbTotals.Controls.Add(lblTafqitValue);
            gbTotals.Dock = DockStyle.Bottom;
            gbTotals.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbTotals.ForeColor = Color.FromArgb(33, 37, 41);
            gbTotals.Location = new Point(0, 741);
            gbTotals.Name = "gbTotals";
            gbTotals.Size = new Size(1845, 107);
            gbTotals.TabIndex = 17;
            gbTotals.TabStop = false;
            gbTotals.Text = "الإجماليات";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(33, 37, 41);
            label1.Location = new Point(1321, 30);
            label1.Name = "label1";
            label1.Size = new Size(80, 24);
            label1.TabIndex = 10;
            label1.Text = "الخصم:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numInvoiceDiscount
            // 
            numInvoiceDiscount.BackColor = Color.White;
            numInvoiceDiscount.DecimalPlaces = 2;
            numInvoiceDiscount.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numInvoiceDiscount.Location = new Point(926, 26);
            numInvoiceDiscount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numInvoiceDiscount.Name = "numInvoiceDiscount";
            numInvoiceDiscount.Size = new Size(178, 32);
            numInvoiceDiscount.TabIndex = 5;
            numInvoiceDiscount.TextAlign = HorizontalAlignment.Center;
            numInvoiceDiscount.ThousandsSeparator = true;
            numInvoiceDiscount.ValueChanged += OnCalculateTotals;
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaid.ForeColor = Color.FromArgb(33, 37, 41);
            lblPaid.Location = new Point(813, 68);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(91, 24);
            lblPaid.TabIndex = 8;
            lblPaid.Text = "المدفوع:";
            lblPaid.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPaid
            // 
            txtPaid.BackColor = Color.White;
            txtPaid.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPaid.Location = new Point(624, 64);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(178, 32);
            txtPaid.TabIndex = 9;
            txtPaid.Text = "0.00";
            txtPaid.TextAlign = HorizontalAlignment.Center;
            txtPaid.TextChanged += OnCalculateTotals;
            // 
            // lblQuickInfo
            // 
            lblQuickInfo.BackColor = Color.FromArgb(170, 220, 170);
            lblQuickInfo.BorderStyle = BorderStyle.FixedSingle;
            lblQuickInfo.Dock = DockStyle.Bottom;
            lblQuickInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblQuickInfo.ForeColor = Color.FromArgb(14, 82, 52);
            lblQuickInfo.Location = new Point(0, 848);
            lblQuickInfo.Name = "lblQuickInfo";
            lblQuickInfo.Padding = new Padding(8, 6, 8, 6);
            lblQuickInfo.Size = new Size(1845, 41);
            lblQuickInfo.TabIndex = 12;
            lblQuickInfo.Text = "عدد الأصناف: 0 | إجمالي الكمية: 0 | الإجمالي: 0.00 | المدفوع: 0.00 | المتبقي: 0.00";
            lblQuickInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(flpToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 39);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Size = new Size(1845, 83);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الفاتورة";
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(lblDocMode);
            flpToolbar.Controls.Add(rbtnModeSale);
            flpToolbar.Controls.Add(rbtnModeReturn);
            flpToolbar.Controls.Add(btnNew);
            flpToolbar.Controls.Add(btnPickInvoice);
            flpToolbar.Controls.Add(btnSaveDraft);
            flpToolbar.Controls.Add(btnPost);
            flpToolbar.Controls.Add(btnPrintA4);
            flpToolbar.Controls.Add(btnPrintReceipt);
            flpToolbar.Controls.Add(chkPrintSummary);
            flpToolbar.Controls.Add(btnCancelInvoice);
            flpToolbar.Controls.Add(btnClose);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.Location = new Point(3, 28);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(6, 0, 6, 0);
            flpToolbar.Size = new Size(1839, 52);
            flpToolbar.TabIndex = 0;
            flpToolbar.WrapContents = false;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Top;
            lblMode.FlatStyle = FlatStyle.Flat;
            lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1845, 39);
            lblMode.TabIndex = 99;
            lblMode.Text = "فاتورة بيع جديدة";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = Color.FromArgb(170, 220, 170);
            tlpRoot.ColumnCount = 3;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1845F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoot.Controls.Add(pnlContent, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1900, 889);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(gbItems);
            pnlContent.Controls.Add(gbTotals);
            pnlContent.Controls.Add(lblQuickInfo);
            pnlContent.Controls.Add(gbEntry);
            pnlContent.Controls.Add(gbInvoiceInfo);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(lblMode);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(28, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1845, 889);
            pnlContent.TabIndex = 0;
            // 
            // frmAddUpdateSalesInvoice
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(1900, 889);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmAddUpdateSalesInvoice";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "فاتورة بيع";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            gbInvoiceInfo.ResumeLayout(false);
            gbInvoiceInfo.PerformLayout();
            tlpCustomerPicker.ResumeLayout(false);
            tlpCustomerPicker.PerformLayout();
            gbEntry.ResumeLayout(false);
            pnlEntry.ResumeLayout(false);
            pnlEntry.PerformLayout();
            gbItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            cmsGridContext.ResumeLayout(false);
            pnlItemActions.ResumeLayout(false);
            flpItemActions.ResumeLayout(false);
            gbTotals.ResumeLayout(false);
            gbTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).EndInit();
            gbToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ========================================================================
        // Field declarations — required by code-behind
        // ========================================================================
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip tooltip;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip liveTip;

        // Mode banner (top)
        private System.Windows.Forms.Label lblMode;

        // Header GroupBox (replaces pnlHeader)
        private System.Windows.Forms.GroupBox gbInvoiceInfo;
        private System.Windows.Forms.Label lblInvoiceNoLabel;
        private System.Windows.Forms.TextBox txtInvoiceNo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.TableLayoutPanel tlpCustomerPicker;
        private System.Windows.Forms.TextBox txtSelectedCustomer;
        private System.Windows.Forms.Button btnPickCustomer;
        private System.Windows.Forms.Label lblWarehouse;
        private System.Windows.Forms.ComboBox cmbWarehouse;
        private System.Windows.Forms.CheckBox chkDefaultWarehouse;
        private System.Windows.Forms.Label lblCashBox;
        private System.Windows.Forms.ComboBox cmbCashBox;
        private System.Windows.Forms.CheckBox chkDefaultCashBox;
        private System.Windows.Forms.Label lblPaymentType;

        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;

        // Entry GroupBox (wraps pnlEntry)
        private System.Windows.Forms.GroupBox gbEntry;
        private System.Windows.Forms.Panel pnlEntry;
        private System.Windows.Forms.Label lblBarcodeLabel;
        private System.Windows.Forms.Label lblItemCodeLabel;
        private System.Windows.Forms.Label lblProductLabel;
        private System.Windows.Forms.Label lblUnitLabel;
        private System.Windows.Forms.Label lblQtyLabel;
        private System.Windows.Forms.Label lblPriceLabel;
        private System.Windows.Forms.Label lblDiscountLabel;
        private System.Windows.Forms.Label lblLineExpiryLabel;
        private System.Windows.Forms.Label lblTotalHeaderLabel;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.ComboBox cmbUnitPrice;
        private System.Windows.Forms.TextBox txtLineDiscount;
        private System.Windows.Forms.DateTimePicker dtpLineExpiry;
        private System.Windows.Forms.Label lblLineTotal;
        private System.Windows.Forms.Button btnAddLine;
        private System.Windows.Forms.Button btnCancelLine;

        // Items GroupBox (wraps dgvItems + pnlItemActions)
        private System.Windows.Forms.GroupBox gbItems;
        private System.Windows.Forms.Panel pnlItemActions;
        private System.Windows.Forms.FlowLayoutPanel flpItemActions;
        private System.Windows.Forms.Button btnEditRow;
        private System.Windows.Forms.Button btnDeleteRow;
        private System.Windows.Forms.Button btnRefreshCatalog;
        private System.Windows.Forms.Button btnToggleGridEdit;
        private System.Windows.Forms.Label lblLockIndicator;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewComboBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpiry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
        private System.Windows.Forms.DataGridViewImageColumn colDelete;
        private System.Windows.Forms.ContextMenuStrip cmsGridContext;
        private System.Windows.Forms.ToolStripMenuItem tsmiEditRow;
        private System.Windows.Forms.ToolStripMenuItem tsmiDeleteRow;
        private System.Windows.Forms.ToolStripMenuItem tsmiCancelEdit;

        // Totals GroupBox (replaces pnlTotals)
        private System.Windows.Forms.GroupBox gbTotals;
        private System.Windows.Forms.NumericUpDown numInvoiceDiscount;
        private System.Windows.Forms.ComboBox cmbDiscountType;
        private System.Windows.Forms.Label lblTafqitLabel;
        private System.Windows.Forms.Label lblTafqitValue;
        private System.Windows.Forms.Label lblExpensesLabel;
        private System.Windows.Forms.TextBox txtExpenses;
        private SalesSystem.Desktop.Controls.Common.MoneyTextBox txtPaid;

        // Quick Info (summary bar between gbTotals and the item-actions bar)
        private System.Windows.Forms.Label lblQuickInfo;

        // Invoice-level toolbar GroupBox (wraps flpToolbar)
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Label lblDocMode;
        private System.Windows.Forms.RadioButton rbtnModeSale;
        private System.Windows.Forms.RadioButton rbtnModeReturn;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPickInvoice;
        private System.Windows.Forms.Button btnSaveDraft;
        private System.Windows.Forms.Button btnPost;
        private System.Windows.Forms.Button btnCancelInvoice;
        private System.Windows.Forms.Button btnPrintA4;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.CheckBox chkPrintSummary;
        private System.Windows.Forms.Button btnClose;
        private Label label1;
        private Label lblPaid;
        private RadioButton rbtnPaymentTypeCash;
        private RadioButton rbtnPaymentTypeCredit;
        private RadioButton rbtnPaymentTypeMixed;

        // Root layout host (frmOpeningStock pattern) — كل العناصر داخل pnlContent
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
        private System.Windows.Forms.Label lblCustomerReq;
        private System.Windows.Forms.Label lblWarehouseReq;
    }
}

