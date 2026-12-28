namespace SalesSystem.Desktop.Screens.Purchases.Forms
{
    partial class frmAddUpdatePurchaseInvoice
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

        // ملاحظات المصمّم:
        //   • RULE-N204: كل لون مكتوب هنا بصيغة Color.FromArgb(Convert.ToInt32(...)) حصراً، والنص/الخط
        //     بقيمهما الحرفية نفسها التي يطبّقها وقت التشغيل — فلا فرق بين المصمّم والتشغيل (RULE-N134/N140).
        //   • RULE-N128: صفر مرجع إلى أي أداة مشتركة داخل المصمّم — الألوان/الخطوط قيم حرفية هنا فقط.
        //   • RULE-N135…N138: الترتيب الثابت من أعلى لأسفل: العنوان ← أوامر المستند ← بيانات الفاتورة ←
        //     **إضافة صنف** ← الأصناف ← شريط الملخّص السريع (lblQuickInfo) ← الإجماليات — مطابق لبنية
        //     الشاشة المرجعية frmAddUpdateSalesInvoice (TASK-022).
        //   • لوحة «إضافة صنف» وحقولها مُعلنة في هذا المصمّم مباشرةً (لا UserControl) — بنفس تخطيط
        //     لوحة الإدخال في frmAddUpdateSalesInvoice؛ وأزرار السطر في صف أوامر الأصناف هنا.
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            errorProvider = new ErrorProvider(components);
            toolTip = new ToolTip(components);
            btnSaveDraft = new Button();
            btnPost = new Button();
            btnCancelInvoice = new Button();
            btnPrintA4 = new Button();
            btnClose = new Button();
            rbtnModePurchase = new RadioButton();
            rbtnModeReturn = new RadioButton();
            btnPickInvoice = new Button();
            btnNew = new Button();
            txtBarcode = new TextBox();
            txtItemCode = new TextBox();
            cmbUnit = new ComboBox();
            txtQuantity = new TextBox();
            cmbPrice = new ComboBox();
            txtDiscount = new TextBox();
            dtpExpiry = new DateTimePicker();
            btnAddLine = new Button();
            btnEditRow = new Button();
            btnDeleteRow = new Button();
            btnCancelLine = new Button();
            chkDefaultWarehouse = new CheckBox();
            chkDefaultCashBox = new CheckBox();
            btnPickSupplier = new Button();
            lblModeDoc = new Label();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            pnlToolbar = new FlowLayoutPanel();
            gbInvoiceInfo = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblInvoiceNoLabel = new Label();
            txtInvoiceNo = new TextBox();
            dtpDate = new DateTimePicker();
            lblStatus = new Label();
            lblSupplier = new Label();
            tlpSupplierPicker = new TableLayoutPanel();
            txtSelectedSupplier = new TextBox();
            txtSupplierId = new TextBox();
            lblWarehouse = new Label();
            pnlWarehouseDefault = new Panel();
            cmbWarehouse = new ComboBox();
            flpPaymentType = new FlowLayoutPanel();
            rbtnPaymentTypeCash = new RadioButton();
            rbtnPaymentTypeCredit = new RadioButton();
            rbtnPaymentTypeMixed = new RadioButton();
            lblCashBox = new Label();
            pnlCashBoxDefault = new Panel();
            cmbCashBox = new ComboBox();
            lblSupplierInvoiceNo = new Label();
            txtSupplierInvoiceNo = new TextBox();
            lblPaymentType = new Label();
            lblDate = new Label();
            gbEntry = new GroupBox();
            pnlEntry = new Panel();
            lblBarcodeCaption = new Label();
            lblItemCodeCaption = new Label();
            lblProductCaption = new Label();
            lblProductName = new Label();
            lblUnitCaption = new Label();
            lblQtyCaption = new Label();
            lblPriceCaption = new Label();
            lblDiscountCaption = new Label();
            lblExpiryCaption = new Label();
            lblTotalCaption = new Label();
            lblLineTotal = new Label();
            gbItems = new GroupBox();
            dgvItems = new DataGridView();
            cmsGridContext = new ContextMenuStrip(components);
            tsmiEditRow = new ToolStripMenuItem();
            tsmiCancelEdit = new ToolStripMenuItem();
            tsmiDeleteRow = new ToolStripMenuItem();
            pnlItemActions = new Panel();
            flpItemActions = new FlowLayoutPanel();
            gbTotals = new GroupBox();
            txtNotes = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblSubTotal = new Label();
            lblSubTotalVal = new Label();
            lblInvoiceDiscount = new Label();
            numInvoiceDiscount = new NumericUpDown();
            lblTotal = new Label();
            lblTotalVal = new Label();
            lblPaid = new Label();
            txtPaid = new SalesSystem.Desktop.Controls.Common.MoneyTextBox();
            lblDue = new Label();
            lblDueVal = new Label();
            lblQuickInfo = new Label();
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            gbToolbar.SuspendLayout();
            pnlToolbar.SuspendLayout();
            gbInvoiceInfo.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tlpSupplierPicker.SuspendLayout();
            pnlWarehouseDefault.SuspendLayout();
            flpPaymentType.SuspendLayout();
            pnlCashBoxDefault.SuspendLayout();
            gbEntry.SuspendLayout();
            pnlEntry.SuspendLayout();
            gbItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            cmsGridContext.SuspendLayout();
            pnlItemActions.SuspendLayout();
            flpItemActions.SuspendLayout();
            gbTotals.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).BeginInit();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.RightToLeft = true;
            // 
            // btnSaveDraft
            // 
            btnSaveDraft.AutoSize = true;
            btnSaveDraft.BackColor = Color.FromArgb(13, 110, 253);
            btnSaveDraft.Dock = DockStyle.Fill;
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnSaveDraft.ForeColor = Color.White;
            btnSaveDraft.Location = new Point(587, 0);
            btnSaveDraft.Margin = new Padding(0, 0, 8, 0);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Padding = new Padding(12, 0, 12, 0);
            btnSaveDraft.Size = new Size(241, 37);
            btnSaveDraft.TabIndex = 0;
            btnSaveDraft.Text = "💾 حفظ مسودة (F3)";
            toolTip.SetToolTip(btnSaveDraft, "حفظ الفاتورة كمسودة — F3");
            btnSaveDraft.UseVisualStyleBackColor = false;
            btnSaveDraft.Click += btnSaveDraft_Click;
            // 
            // btnPost
            // 
            btnPost.AutoSize = true;
            btnPost.BackColor = Color.FromArgb(25, 135, 84);
            btnPost.Dock = DockStyle.Fill;
            btnPost.FlatStyle = FlatStyle.Flat;
            btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(439, 0);
            btnPost.Margin = new Padding(0, 0, 8, 0);
            btnPost.Name = "btnPost";
            btnPost.Padding = new Padding(12, 0, 12, 0);
            btnPost.Size = new Size(140, 37);
            btnPost.TabIndex = 1;
            btnPost.Text = "📤 ترحيل";
            toolTip.SetToolTip(btnPost, "ترحيل الفاتورة وزيادة المخزون — على هذا الزر فقط (F4 مخصّص لمنتقي الأصناف في لوحة الإضافة)");
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
            // 
            // btnCancelInvoice
            // 
            btnCancelInvoice.AutoSize = true;
            btnCancelInvoice.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelInvoice.Dock = DockStyle.Fill;
            btnCancelInvoice.FlatStyle = FlatStyle.Flat;
            btnCancelInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancelInvoice.ForeColor = Color.White;
            btnCancelInvoice.Location = new Point(240, 0);
            btnCancelInvoice.Margin = new Padding(0, 0, 8, 0);
            btnCancelInvoice.Name = "btnCancelInvoice";
            btnCancelInvoice.Padding = new Padding(12, 0, 12, 0);
            btnCancelInvoice.Size = new Size(191, 37);
            btnCancelInvoice.TabIndex = 2;
            btnCancelInvoice.Text = "🚫 إلغاء الفاتورة";
            toolTip.SetToolTip(btnCancelInvoice, "إلغاء مرتجع الشراء المُرحَّل (وضع المرتجع) — الفاتورة المُرحَّلة لا تُلغى بل تُعكس بمرتجع شراء");
            btnCancelInvoice.UseVisualStyleBackColor = false;
            btnCancelInvoice.Click += btnCancelInvoice_Click;
            // 
            // btnPrintA4
            // 
            btnPrintA4.AutoSize = true;
            btnPrintA4.BackColor = Color.FromArgb(23, 162, 184);
            btnPrintA4.Dock = DockStyle.Fill;
            btnPrintA4.FlatStyle = FlatStyle.Flat;
            btnPrintA4.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPrintA4.ForeColor = Color.White;
            btnPrintA4.Location = new Point(65, 0);
            btnPrintA4.Margin = new Padding(0, 0, 8, 0);
            btnPrintA4.Name = "btnPrintA4";
            btnPrintA4.Padding = new Padding(12, 0, 12, 0);
            btnPrintA4.Size = new Size(167, 37);
            btnPrintA4.TabIndex = 3;
            btnPrintA4.Text = "🖨 طباعة A4";
            toolTip.SetToolTip(btnPrintA4, "معاينة وطباعة الفاتورة A4");
            btnPrintA4.UseVisualStyleBackColor = false;
            btnPrintA4.Click += btnPrintA4_Click;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.Dock = DockStyle.Fill;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(-131, 0);
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(188, 37);
            btnClose.TabIndex = 4;
            btnClose.Text = "✖ إغلاق (Esc)";
            toolTip.SetToolTip(btnClose, "إغلاق الشاشة — Esc");
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // rbtnModePurchase
            // 
            rbtnModePurchase.AutoSize = true;
            rbtnModePurchase.BackColor = Color.FromArgb(170, 220, 170);
            rbtnModePurchase.Checked = true;
            rbtnModePurchase.Font = new Font("Tahoma", 10F);
            rbtnModePurchase.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnModePurchase.Location = new Point(1313, 9);
            rbtnModePurchase.Margin = new Padding(2, 9, 2, 0);
            rbtnModePurchase.Name = "rbtnModePurchase";
            rbtnModePurchase.Size = new Size(127, 28);
            rbtnModePurchase.TabIndex = 11;
            rbtnModePurchase.TabStop = true;
            rbtnModePurchase.Text = "فاتورة شراء";
            toolTip.SetToolTip(rbtnModePurchase, "وضع المستند الحالي: فاتورة شراء");
            rbtnModePurchase.UseVisualStyleBackColor = false;
            rbtnModePurchase.CheckedChanged += DocumentMode_CheckedChanged;
            // 
            // rbtnModeReturn
            // 
            rbtnModeReturn.AutoSize = true;
            rbtnModeReturn.BackColor = Color.FromArgb(170, 220, 170);
            rbtnModeReturn.Font = new Font("Tahoma", 10F);
            rbtnModeReturn.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnModeReturn.Location = new Point(1177, 9);
            rbtnModeReturn.Margin = new Padding(2, 9, 2, 0);
            rbtnModeReturn.Name = "rbtnModeReturn";
            rbtnModeReturn.Size = new Size(132, 28);
            rbtnModeReturn.TabIndex = 12;
            rbtnModeReturn.Text = "مرتجع شراء";
            toolTip.SetToolTip(rbtnModeReturn, "وضع المستند: مرتجع شراء — يبدأ مستنداً جديداً");
            rbtnModeReturn.UseVisualStyleBackColor = false;
            rbtnModeReturn.CheckedChanged += DocumentMode_CheckedChanged;
            // 
            // btnPickInvoice
            // 
            btnPickInvoice.AutoSize = true;
            btnPickInvoice.BackColor = Color.FromArgb(108, 117, 125);
            btnPickInvoice.Dock = DockStyle.Fill;
            btnPickInvoice.FlatStyle = FlatStyle.Flat;
            btnPickInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPickInvoice.ForeColor = Color.White;
            btnPickInvoice.Location = new Point(984, 0);
            btnPickInvoice.Margin = new Padding(0, 0, 8, 0);
            btnPickInvoice.Name = "btnPickInvoice";
            btnPickInvoice.Padding = new Padding(12, 0, 12, 0);
            btnPickInvoice.Size = new Size(191, 37);
            btnPickInvoice.TabIndex = 13;
            btnPickInvoice.Text = "✅ اختيار فاتورة";
            toolTip.SetToolTip(btnPickInvoice, "تعبئة المرتجع من فاتورة شراء موجودة (وضع المرتجع)");
            btnPickInvoice.UseVisualStyleBackColor = false;
            btnPickInvoice.Visible = false;
            btnPickInvoice.Click += btnPickInvoice_Click;
            // 
            // btnNew
            // 
            btnNew.AutoSize = true;
            btnNew.BackColor = Color.FromArgb(13, 110, 253);
            btnNew.Dock = DockStyle.Fill;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(836, 0);
            btnNew.Margin = new Padding(0, 0, 8, 0);
            btnNew.Name = "btnNew";
            btnNew.Padding = new Padding(12, 0, 12, 0);
            btnNew.Size = new Size(140, 37);
            btnNew.TabIndex = 14;
            btnNew.Text = "🆕 جديد";
            toolTip.SetToolTip(btnNew, "مستند جديد فارغ (F2)");
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // txtBarcode
            // 
            txtBarcode.BackColor = Color.White;
            txtBarcode.BorderStyle = BorderStyle.FixedSingle;
            txtBarcode.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            txtBarcode.Location = new Point(1322, 31);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(260, 34);
            txtBarcode.TabIndex = 1;
            txtBarcode.TextAlign = HorizontalAlignment.Center;
            toolTip.SetToolTip(txtBarcode, "امسح الباركود ثم Enter — أو F4 لمنتقي الأصناف");
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            txtBarcode.PreviewKeyDown += Entry_PreviewKeyDown;
            // 
            // txtItemCode
            // 
            txtItemCode.BackColor = Color.White;
            txtItemCode.BorderStyle = BorderStyle.FixedSingle;
            txtItemCode.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            txtItemCode.Location = new Point(1208, 31);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.ReadOnly = true;
            txtItemCode.Size = new Size(104, 34);
            txtItemCode.TabIndex = 3;
            txtItemCode.TabStop = false;
            txtItemCode.TextAlign = HorizontalAlignment.Center;
            toolTip.SetToolTip(txtItemCode, "كود الصنف (يُملأ تلقائياً عند اختيار الصنف)");
            // 
            // cmbUnit
            // 
            cmbUnit.BackColor = Color.White;
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.FlatStyle = FlatStyle.Flat;
            cmbUnit.Font = new Font("Tahoma", 11F);
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Location = new Point(784, 31);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(134, 35);
            cmbUnit.TabIndex = 7;
            toolTip.SetToolTip(cmbUnit, "وحدة الصنف — تغييرها يعيد السعر الافتراضي للوحدة");
            cmbUnit.SelectedIndexChanged += cmbUnit_SelectedIndexChanged;
            cmbUnit.KeyDown += Entry_KeyDown;
            cmbUnit.PreviewKeyDown += Entry_PreviewKeyDown;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.White;
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            txtQuantity.Location = new Point(658, 31);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(116, 34);
            txtQuantity.TabIndex = 9;
            txtQuantity.Text = "1";
            txtQuantity.TextAlign = HorizontalAlignment.Center;
            toolTip.SetToolTip(txtQuantity, "الكمية — يجب أن تكون أكبر من صفر");
            txtQuantity.TextChanged += Entry_Amount_TextChanged;
            txtQuantity.KeyDown += Entry_KeyDown;
            txtQuantity.PreviewKeyDown += Entry_PreviewKeyDown;
            // 
            // cmbPrice
            // 
            cmbPrice.BackColor = Color.White;
            cmbPrice.FlatStyle = FlatStyle.Flat;
            cmbPrice.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            cmbPrice.FormattingEnabled = true;
            cmbPrice.Location = new Point(532, 31);
            cmbPrice.Name = "cmbPrice";
            cmbPrice.Size = new Size(116, 35);
            cmbPrice.TabIndex = 11;
            cmbPrice.Text = "0.00";
            toolTip.SetToolTip(cmbPrice, "السعر — اختر من القائمة أو اكتب الرقم");
            cmbPrice.TextChanged += Entry_Amount_TextChanged;
            cmbPrice.KeyDown += Entry_KeyDown;
            cmbPrice.PreviewKeyDown += Entry_PreviewKeyDown;
            // 
            // txtDiscount
            // 
            txtDiscount.BackColor = Color.White;
            txtDiscount.BorderStyle = BorderStyle.FixedSingle;
            txtDiscount.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            txtDiscount.Location = new Point(416, 31);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(106, 34);
            txtDiscount.TabIndex = 13;
            txtDiscount.Text = "0";
            txtDiscount.TextAlign = HorizontalAlignment.Center;
            toolTip.SetToolTip(txtDiscount, "خصم السطر — لا يتجاوز (الكمية × السعر)");
            txtDiscount.TextChanged += Entry_Amount_TextChanged;
            txtDiscount.KeyDown += Entry_KeyDown;
            txtDiscount.PreviewKeyDown += Entry_PreviewKeyDown;
            // 
            // dtpExpiry
            // 
            dtpExpiry.BackColor = Color.White;
            dtpExpiry.CustomFormat = "yyyy/MM/dd";
            dtpExpiry.Enabled = false;
            dtpExpiry.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dtpExpiry.Format = DateTimePickerFormat.Custom;
            dtpExpiry.Location = new Point(209, 32);
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Size = new Size(197, 32);
            dtpExpiry.TabIndex = 15;
            toolTip.SetToolTip(dtpExpiry, "تاريخ انتهاء صلاحية السطر — يُفعَّل تلقائياً للصنف المسجّل «ينتهي؟ = نعم»");
            dtpExpiry.KeyDown += Entry_KeyDown;
            dtpExpiry.PreviewKeyDown += Entry_PreviewKeyDown;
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
            btnAddLine.Location = new Point(1531, 9);
            btnAddLine.MaximumSize = new Size(0, 35);
            btnAddLine.MinimumSize = new Size(0, 35);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Padding = new Padding(12, 0, 12, 0);
            btnAddLine.Size = new Size(130, 35);
            btnAddLine.TabIndex = 0;
            btnAddLine.Text = "➕ إضافة";
            toolTip.SetToolTip(btnAddLine, "إضافة السطر المدخل إلى الجدول (Enter)");
            btnAddLine.UseVisualStyleBackColor = false;
            btnAddLine.Click += btnAddLine_Click;
            // 
            // btnEditRow
            // 
            btnEditRow.AutoSize = true;
            btnEditRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEditRow.BackColor = Color.FromArgb(255, 193, 7);
            btnEditRow.Cursor = Cursors.Hand;
            btnEditRow.FlatAppearance.BorderSize = 0;
            btnEditRow.FlatStyle = FlatStyle.Flat;
            btnEditRow.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnEditRow.ForeColor = Color.FromArgb(30, 41, 59);
            btnEditRow.Location = new Point(1397, 9);
            btnEditRow.MaximumSize = new Size(0, 35);
            btnEditRow.MinimumSize = new Size(0, 35);
            btnEditRow.Name = "btnEditRow";
            btnEditRow.Padding = new Padding(12, 0, 12, 0);
            btnEditRow.Size = new Size(128, 35);
            btnEditRow.TabIndex = 1;
            btnEditRow.Text = "✏ تعديل";
            toolTip.SetToolTip(btnEditRow, "تعديل السطر المحدد (تحميله في لوحة الإدخال)");
            btnEditRow.UseVisualStyleBackColor = false;
            btnEditRow.Click += btnEditRow_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.AutoSize = true;
            btnDeleteRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDeleteRow.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteRow.Cursor = Cursors.Hand;
            btnDeleteRow.FlatAppearance.BorderSize = 0;
            btnDeleteRow.FlatStyle = FlatStyle.Flat;
            btnDeleteRow.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnDeleteRow.ForeColor = Color.White;
            btnDeleteRow.Location = new Point(1270, 9);
            btnDeleteRow.MaximumSize = new Size(0, 35);
            btnDeleteRow.MinimumSize = new Size(0, 35);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Padding = new Padding(12, 0, 12, 0);
            btnDeleteRow.Size = new Size(121, 35);
            btnDeleteRow.TabIndex = 2;
            btnDeleteRow.Text = "🗑 حذف";
            toolTip.SetToolTip(btnDeleteRow, "حذف السطر المحدد");
            btnDeleteRow.UseVisualStyleBackColor = false;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // btnCancelLine
            // 
            btnCancelLine.AutoSize = true;
            btnCancelLine.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancelLine.BackColor = Color.FromArgb(255, 193, 7);
            btnCancelLine.Cursor = Cursors.Hand;
            btnCancelLine.Enabled = false;
            btnCancelLine.FlatAppearance.BorderSize = 0;
            btnCancelLine.FlatStyle = FlatStyle.Flat;
            btnCancelLine.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancelLine.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancelLine.Location = new Point(1076, 9);
            btnCancelLine.MaximumSize = new Size(0, 35);
            btnCancelLine.MinimumSize = new Size(0, 35);
            btnCancelLine.Name = "btnCancelLine";
            btnCancelLine.Padding = new Padding(12, 0, 12, 0);
            btnCancelLine.Size = new Size(188, 35);
            btnCancelLine.TabIndex = 3;
            btnCancelLine.Text = "✖ إلغاء التعديل";
            toolTip.SetToolTip(btnCancelLine, "إلغاء وضع التعديل والعودة للإضافة (Esc)");
            btnCancelLine.UseVisualStyleBackColor = false;
            btnCancelLine.Click += btnCancelLine_Click;
            // 
            // chkDefaultWarehouse
            // 
            chkDefaultWarehouse.AutoSize = true;
            chkDefaultWarehouse.BackColor = Color.FromArgb(170, 220, 170);
            chkDefaultWarehouse.Cursor = Cursors.Hand;
            chkDefaultWarehouse.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            chkDefaultWarehouse.ForeColor = Color.FromArgb(14, 82, 52);
            chkDefaultWarehouse.Location = new Point(0, 5);
            chkDefaultWarehouse.Name = "chkDefaultWarehouse";
            chkDefaultWarehouse.Size = new Size(112, 26);
            chkDefaultWarehouse.TabIndex = 1;
            chkDefaultWarehouse.Text = "افتراضي";
            toolTip.SetToolTip(chkDefaultWarehouse, "استخدام المخزن الافتراضي المحفوظ في إعدادات النظام");
            chkDefaultWarehouse.UseVisualStyleBackColor = false;
            // 
            // chkDefaultCashBox
            // 
            chkDefaultCashBox.AutoSize = true;
            chkDefaultCashBox.BackColor = Color.FromArgb(170, 220, 170);
            chkDefaultCashBox.Cursor = Cursors.Hand;
            chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            chkDefaultCashBox.ForeColor = Color.FromArgb(14, 82, 52);
            chkDefaultCashBox.Location = new Point(0, 5);
            chkDefaultCashBox.Name = "chkDefaultCashBox";
            chkDefaultCashBox.Size = new Size(112, 26);
            chkDefaultCashBox.TabIndex = 1;
            chkDefaultCashBox.Text = "افتراضي";
            toolTip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
            chkDefaultCashBox.UseVisualStyleBackColor = false;
            // 
            // btnPickSupplier
            // 
            btnPickSupplier.BackColor = Color.FromArgb(23, 162, 184);
            btnPickSupplier.Cursor = Cursors.Hand;
            btnPickSupplier.Dock = DockStyle.Fill;
            btnPickSupplier.FlatAppearance.BorderSize = 0;
            btnPickSupplier.FlatStyle = FlatStyle.Flat;
            btnPickSupplier.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPickSupplier.ForeColor = Color.White;
            btnPickSupplier.Location = new Point(2, 2);
            btnPickSupplier.Margin = new Padding(2);
            btnPickSupplier.Name = "btnPickSupplier";
            btnPickSupplier.Padding = new Padding(12, 0, 12, 0);
            btnPickSupplier.Size = new Size(121, 35);
            btnPickSupplier.TabIndex = 1;
            btnPickSupplier.Text = "✅ اختيار مورد";
            toolTip.SetToolTip(btnPickSupplier, "اختيار المورد من قائمة الموردين بالبحث");
            btnPickSupplier.UseVisualStyleBackColor = false;
            btnPickSupplier.Click += btnPickSupplier_Click;
            // 
            // lblModeDoc
            // 
            lblModeDoc.AutoSize = true;
            lblModeDoc.BackColor = Color.Transparent;
            lblModeDoc.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblModeDoc.ForeColor = Color.FromArgb(14, 82, 52);
            lblModeDoc.Location = new Point(1444, 10);
            lblModeDoc.Margin = new Padding(8, 10, 2, 0);
            lblModeDoc.Name = "lblModeDoc";
            lblModeDoc.Size = new Size(132, 24);
            lblModeDoc.TabIndex = 10;
            lblModeDoc.Text = "نوع المستند:";
            lblModeDoc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Top;
            lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1688, 46);
            lblMode.TabIndex = 0;
            lblMode.Text = "(( فاتورة مشتريات جديدة ))";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(pnlToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbToolbar.Location = new Point(0, 46);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(8, 6, 8, 6);
            gbToolbar.Size = new Size(1688, 85);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الفاتورة";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(170, 220, 170);
            pnlToolbar.Controls.Add(lblModeDoc);
            pnlToolbar.Controls.Add(rbtnModePurchase);
            pnlToolbar.Controls.Add(rbtnModeReturn);
            pnlToolbar.Controls.Add(btnPickInvoice);
            pnlToolbar.Controls.Add(btnNew);
            pnlToolbar.Controls.Add(btnSaveDraft);
            pnlToolbar.Controls.Add(btnPost);
            pnlToolbar.Controls.Add(btnCancelInvoice);
            pnlToolbar.Controls.Add(btnPrintA4);
            pnlToolbar.Controls.Add(btnClose);
            pnlToolbar.Location = new Point(8, 31);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1584, 48);
            pnlToolbar.TabIndex = 0;
            pnlToolbar.WrapContents = false;
            // 
            // gbInvoiceInfo
            // 
            gbInvoiceInfo.BackColor = Color.FromArgb(170, 220, 170);
            gbInvoiceInfo.Controls.Add(tableLayoutPanel1);
            gbInvoiceInfo.Dock = DockStyle.Top;
            gbInvoiceInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbInvoiceInfo.Location = new Point(0, 131);
            gbInvoiceInfo.Name = "gbInvoiceInfo";
            gbInvoiceInfo.Padding = new Padding(8, 4, 8, 6);
            gbInvoiceInfo.Size = new Size(1688, 168);
            gbInvoiceInfo.TabIndex = 0;
            gbInvoiceInfo.TabStop = false;
            gbInvoiceInfo.Text = "بيانات الفاتورة";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(170, 220, 170);
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 133F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 149F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 133F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel1.Controls.Add(lblInvoiceNoLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(txtInvoiceNo, 1, 0);
            tableLayoutPanel1.Controls.Add(dtpDate, 3, 0);
            tableLayoutPanel1.Controls.Add(lblStatus, 5, 0);
            tableLayoutPanel1.Controls.Add(lblSupplier, 0, 1);
            tableLayoutPanel1.Controls.Add(tlpSupplierPicker, 1, 1);
            tableLayoutPanel1.Controls.Add(lblWarehouse, 2, 1);
            tableLayoutPanel1.Controls.Add(pnlWarehouseDefault, 3, 1);
            tableLayoutPanel1.Controls.Add(flpPaymentType, 5, 1);
            tableLayoutPanel1.Controls.Add(lblCashBox, 0, 2);
            tableLayoutPanel1.Controls.Add(pnlCashBoxDefault, 1, 2);
            tableLayoutPanel1.Controls.Add(lblSupplierInvoiceNo, 2, 2);
            tableLayoutPanel1.Controls.Add(txtSupplierInvoiceNo, 3, 2);
            tableLayoutPanel1.Controls.Add(lblPaymentType, 4, 1);
            tableLayoutPanel1.Controls.Add(lblDate, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(8, 29);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Size = new Size(1672, 133);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblInvoiceNoLabel
            // 
            lblInvoiceNoLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblInvoiceNoLabel.AutoSize = true;
            lblInvoiceNoLabel.Location = new Point(1542, 7);
            lblInvoiceNoLabel.Name = "lblInvoiceNoLabel";
            lblInvoiceNoLabel.Size = new Size(127, 24);
            lblInvoiceNoLabel.TabIndex = 0;
            lblInvoiceNoLabel.Text = "رقم الفاتورة:";
            lblInvoiceNoLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtInvoiceNo.BackColor = Color.White;
            txtInvoiceNo.BorderStyle = BorderStyle.FixedSingle;
            txtInvoiceNo.Font = new Font("Tahoma", 10F);
            txtInvoiceNo.ForeColor = Color.FromArgb(33, 37, 41);
            txtInvoiceNo.Location = new Point(1128, 3);
            txtInvoiceNo.MaxLength = 10;
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(408, 32);
            txtInvoiceNo.TabIndex = 1;
            // 
            // dtpDate
            // 
            dtpDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDate.BackColor = Color.White;
            dtpDate.Font = new Font("Tahoma", 10F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(565, 3);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(408, 32);
            dtpDate.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.FromArgb(13, 110, 253);
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(3, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(423, 39);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "جديد";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSupplier
            // 
            lblSupplier.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(1542, 46);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(127, 24);
            lblSupplier.TabIndex = 5;
            lblSupplier.Text = "المورد: *";
            lblSupplier.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpSupplierPicker
            // 
            tlpSupplierPicker.BackColor = Color.FromArgb(170, 220, 170);
            tlpSupplierPicker.ColumnCount = 3;
            tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlpSupplierPicker.Controls.Add(txtSelectedSupplier, 0, 0);
            tlpSupplierPicker.Controls.Add(txtSupplierId, 1, 0);
            tlpSupplierPicker.Controls.Add(btnPickSupplier, 2, 0);
            tlpSupplierPicker.Dock = DockStyle.Fill;
            tlpSupplierPicker.Location = new Point(1125, 39);
            tlpSupplierPicker.Margin = new Padding(0);
            tlpSupplierPicker.Name = "tlpSupplierPicker";
            tlpSupplierPicker.RowCount = 1;
            tlpSupplierPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSupplierPicker.Size = new Size(414, 39);
            tlpSupplierPicker.TabIndex = 6;
            // 
            // txtSelectedSupplier
            // 
            txtSelectedSupplier.BackColor = Color.White;
            txtSelectedSupplier.BorderStyle = BorderStyle.FixedSingle;
            txtSelectedSupplier.Dock = DockStyle.Fill;
            txtSelectedSupplier.Font = new Font("Tahoma", 10F);
            txtSelectedSupplier.ForeColor = Color.FromArgb(33, 37, 41);
            txtSelectedSupplier.Location = new Point(185, 3);
            txtSelectedSupplier.Margin = new Padding(2, 3, 2, 3);
            txtSelectedSupplier.Name = "txtSelectedSupplier";
            txtSelectedSupplier.ReadOnly = true;
            txtSelectedSupplier.Size = new Size(227, 32);
            txtSelectedSupplier.TabIndex = 0;
            txtSelectedSupplier.TabStop = false;
            txtSelectedSupplier.TextAlign = HorizontalAlignment.Right;
            // 
            // txtSupplierId
            // 
            txtSupplierId.BackColor = SystemColors.Control;
            txtSupplierId.BorderStyle = BorderStyle.FixedSingle;
            txtSupplierId.Dock = DockStyle.Fill;
            txtSupplierId.Enabled = false;
            txtSupplierId.Font = new Font("Tahoma", 10F);
            txtSupplierId.ForeColor = Color.FromArgb(33, 37, 41);
            txtSupplierId.Location = new Point(127, 3);
            txtSupplierId.Margin = new Padding(2, 3, 2, 3);
            txtSupplierId.Name = "txtSupplierId";
            txtSupplierId.ReadOnly = true;
            txtSupplierId.Size = new Size(54, 32);
            txtSupplierId.TabIndex = 2;
            txtSupplierId.TabStop = false;
            txtSupplierId.TextAlign = HorizontalAlignment.Center;
            toolTip.SetToolTip(txtSupplierId, "رقم المورد في قاعدة البيانات");
            // 
            // lblWarehouse
            // 
            lblWarehouse.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblWarehouse.AutoSize = true;
            lblWarehouse.Location = new Point(979, 46);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(143, 24);
            lblWarehouse.TabIndex = 7;
            lblWarehouse.Text = "المستودع: *";
            lblWarehouse.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlWarehouseDefault
            // 
            pnlWarehouseDefault.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlWarehouseDefault.BackColor = Color.FromArgb(170, 220, 170);
            pnlWarehouseDefault.Controls.Add(cmbWarehouse);
            pnlWarehouseDefault.Controls.Add(chkDefaultWarehouse);
            pnlWarehouseDefault.Location = new Point(565, 42);
            pnlWarehouseDefault.Name = "pnlWarehouseDefault";
            pnlWarehouseDefault.Size = new Size(408, 33);
            pnlWarehouseDefault.TabIndex = 8;
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbWarehouse.BackColor = Color.White;
            cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouse.FlatStyle = FlatStyle.Flat;
            cmbWarehouse.Font = new Font("Tahoma", 10F);
            cmbWarehouse.Location = new Point(104, 0);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(304, 32);
            cmbWarehouse.TabIndex = 0;
            // 
            // flpPaymentType
            // 
            flpPaymentType.BackColor = Color.FromArgb(170, 220, 170);
            flpPaymentType.Controls.Add(rbtnPaymentTypeCash);
            flpPaymentType.Controls.Add(rbtnPaymentTypeCredit);
            flpPaymentType.Controls.Add(rbtnPaymentTypeMixed);
            flpPaymentType.Dock = DockStyle.Fill;
            flpPaymentType.Location = new Point(3, 42);
            flpPaymentType.Name = "flpPaymentType";
            flpPaymentType.Padding = new Padding(6, 4, 6, 0);
            flpPaymentType.RightToLeft = RightToLeft.Yes;
            flpPaymentType.Size = new Size(423, 33);
            flpPaymentType.TabIndex = 10;
            flpPaymentType.WrapContents = false;
            // 
            // rbtnPaymentTypeCash
            // 
            rbtnPaymentTypeCash.AutoSize = true;
            rbtnPaymentTypeCash.BackColor = Color.FromArgb(170, 220, 170);
            rbtnPaymentTypeCash.Checked = true;
            rbtnPaymentTypeCash.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            rbtnPaymentTypeCash.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnPaymentTypeCash.Location = new Point(340, 4);
            rbtnPaymentTypeCash.Margin = new Padding(6, 0, 6, 0);
            rbtnPaymentTypeCash.Name = "rbtnPaymentTypeCash";
            rbtnPaymentTypeCash.Size = new Size(65, 28);
            rbtnPaymentTypeCash.TabIndex = 15;
            rbtnPaymentTypeCash.TabStop = true;
            rbtnPaymentTypeCash.Text = "نقد";
            rbtnPaymentTypeCash.UseVisualStyleBackColor = false;
            // 
            // rbtnPaymentTypeCredit
            // 
            rbtnPaymentTypeCredit.AutoSize = true;
            rbtnPaymentTypeCredit.BackColor = Color.FromArgb(170, 220, 170);
            rbtnPaymentTypeCredit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            rbtnPaymentTypeCredit.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnPaymentTypeCredit.Location = new Point(256, 4);
            rbtnPaymentTypeCredit.Margin = new Padding(6, 0, 6, 0);
            rbtnPaymentTypeCredit.Name = "rbtnPaymentTypeCredit";
            rbtnPaymentTypeCredit.Size = new Size(72, 28);
            rbtnPaymentTypeCredit.TabIndex = 16;
            rbtnPaymentTypeCredit.Text = "آجل";
            rbtnPaymentTypeCredit.UseVisualStyleBackColor = false;
            // 
            // rbtnPaymentTypeMixed
            // 
            rbtnPaymentTypeMixed.AutoSize = true;
            rbtnPaymentTypeMixed.BackColor = Color.FromArgb(170, 220, 170);
            rbtnPaymentTypeMixed.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            rbtnPaymentTypeMixed.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnPaymentTypeMixed.Location = new Point(149, 4);
            rbtnPaymentTypeMixed.Margin = new Padding(6, 0, 6, 0);
            rbtnPaymentTypeMixed.Name = "rbtnPaymentTypeMixed";
            rbtnPaymentTypeMixed.Size = new Size(95, 28);
            rbtnPaymentTypeMixed.TabIndex = 17;
            rbtnPaymentTypeMixed.Text = "مختلط";
            rbtnPaymentTypeMixed.UseVisualStyleBackColor = false;
            // 
            // lblCashBox
            // 
            lblCashBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblCashBox.AutoSize = true;
            lblCashBox.Location = new Point(1542, 93);
            lblCashBox.Name = "lblCashBox";
            lblCashBox.Size = new Size(127, 24);
            lblCashBox.TabIndex = 11;
            lblCashBox.Text = "الصندوق:";
            lblCashBox.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCashBoxDefault
            // 
            pnlCashBoxDefault.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlCashBoxDefault.BackColor = Color.FromArgb(170, 220, 170);
            pnlCashBoxDefault.Controls.Add(cmbCashBox);
            pnlCashBoxDefault.Controls.Add(chkDefaultCashBox);
            pnlCashBoxDefault.Location = new Point(1128, 89);
            pnlCashBoxDefault.Name = "pnlCashBoxDefault";
            pnlCashBoxDefault.Size = new Size(408, 33);
            pnlCashBoxDefault.TabIndex = 12;
            // 
            // cmbCashBox
            // 
            cmbCashBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCashBox.BackColor = Color.White;
            cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCashBox.FlatStyle = FlatStyle.Flat;
            cmbCashBox.Font = new Font("Tahoma", 10F);
            cmbCashBox.Location = new Point(104, 0);
            cmbCashBox.Name = "cmbCashBox";
            cmbCashBox.Size = new Size(304, 32);
            cmbCashBox.TabIndex = 0;
            // 
            // lblSupplierInvoiceNo
            // 
            lblSupplierInvoiceNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSupplierInvoiceNo.AutoSize = true;
            lblSupplierInvoiceNo.Location = new Point(979, 93);
            lblSupplierInvoiceNo.Name = "lblSupplierInvoiceNo";
            lblSupplierInvoiceNo.Size = new Size(143, 24);
            lblSupplierInvoiceNo.TabIndex = 13;
            lblSupplierInvoiceNo.Text = "فاتورة المورد:";
            lblSupplierInvoiceNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSupplierInvoiceNo
            // 
            txtSupplierInvoiceNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSupplierInvoiceNo.BackColor = Color.White;
            txtSupplierInvoiceNo.BorderStyle = BorderStyle.FixedSingle;
            txtSupplierInvoiceNo.Font = new Font("Tahoma", 10F);
            txtSupplierInvoiceNo.ForeColor = Color.FromArgb(33, 37, 41);
            txtSupplierInvoiceNo.Location = new Point(565, 89);
            txtSupplierInvoiceNo.MaxLength = 50;
            txtSupplierInvoiceNo.Name = "txtSupplierInvoiceNo";
            txtSupplierInvoiceNo.Size = new Size(408, 32);
            txtSupplierInvoiceNo.TabIndex = 14;
            // 
            // lblPaymentType
            // 
            lblPaymentType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblPaymentType.AutoSize = true;
            lblPaymentType.Location = new Point(432, 46);
            lblPaymentType.Name = "lblPaymentType";
            lblPaymentType.Size = new Size(127, 24);
            lblPaymentType.TabIndex = 9;
            lblPaymentType.Text = "نوع الدفع:";
            lblPaymentType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDate
            // 
            lblDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblDate.AutoSize = true;
            lblDate.Location = new Point(979, 7);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(143, 24);
            lblDate.TabIndex = 2;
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
            gbEntry.Location = new Point(0, 299);
            gbEntry.Name = "gbEntry";
            gbEntry.Padding = new Padding(3, 4, 3, 4);
            gbEntry.RightToLeft = RightToLeft.Yes;
            gbEntry.Size = new Size(1688, 104);
            gbEntry.TabIndex = 3;
            gbEntry.TabStop = false;
            gbEntry.Text = "إضافة صنف";
            // 
            // pnlEntry
            // 
            pnlEntry.BackColor = Color.FromArgb(170, 220, 170);
            pnlEntry.BorderStyle = BorderStyle.FixedSingle;
            pnlEntry.Controls.Add(lblBarcodeCaption);
            pnlEntry.Controls.Add(txtBarcode);
            pnlEntry.Controls.Add(lblItemCodeCaption);
            pnlEntry.Controls.Add(txtItemCode);
            pnlEntry.Controls.Add(lblProductCaption);
            pnlEntry.Controls.Add(lblProductName);
            pnlEntry.Controls.Add(lblUnitCaption);
            pnlEntry.Controls.Add(cmbUnit);
            pnlEntry.Controls.Add(lblQtyCaption);
            pnlEntry.Controls.Add(txtQuantity);
            pnlEntry.Controls.Add(lblPriceCaption);
            pnlEntry.Controls.Add(cmbPrice);
            pnlEntry.Controls.Add(lblDiscountCaption);
            pnlEntry.Controls.Add(txtDiscount);
            pnlEntry.Controls.Add(lblExpiryCaption);
            pnlEntry.Controls.Add(dtpExpiry);
            pnlEntry.Controls.Add(lblTotalCaption);
            pnlEntry.Controls.Add(lblLineTotal);
            pnlEntry.Dock = DockStyle.Fill;
            pnlEntry.Font = new Font("Tahoma", 10F);
            pnlEntry.Location = new Point(3, 29);
            pnlEntry.Name = "pnlEntry";
            pnlEntry.RightToLeft = RightToLeft.Yes;
            pnlEntry.Size = new Size(1682, 71);
            pnlEntry.TabIndex = 0;
            // 
            // lblBarcodeCaption
            // 
            lblBarcodeCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblBarcodeCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblBarcodeCaption.Location = new Point(1322, 6);
            lblBarcodeCaption.Name = "lblBarcodeCaption";
            lblBarcodeCaption.Size = new Size(260, 22);
            lblBarcodeCaption.TabIndex = 0;
            lblBarcodeCaption.Text = "الباركود";
            lblBarcodeCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblItemCodeCaption
            // 
            lblItemCodeCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblItemCodeCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblItemCodeCaption.Location = new Point(1208, 6);
            lblItemCodeCaption.Name = "lblItemCodeCaption";
            lblItemCodeCaption.Size = new Size(104, 22);
            lblItemCodeCaption.TabIndex = 2;
            lblItemCodeCaption.Text = "رقم الصنف";
            lblItemCodeCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProductCaption
            // 
            lblProductCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblProductCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblProductCaption.Location = new Point(928, 6);
            lblProductCaption.Name = "lblProductCaption";
            lblProductCaption.Size = new Size(270, 22);
            lblProductCaption.TabIndex = 4;
            lblProductCaption.Text = "المنتج";
            lblProductCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProductName
            // 
            lblProductName.BackColor = Color.White;
            lblProductName.BorderStyle = BorderStyle.FixedSingle;
            lblProductName.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblProductName.Location = new Point(928, 31);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(270, 34);
            lblProductName.TabIndex = 5;
            lblProductName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUnitCaption
            // 
            lblUnitCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblUnitCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblUnitCaption.Location = new Point(784, 6);
            lblUnitCaption.Name = "lblUnitCaption";
            lblUnitCaption.Size = new Size(134, 22);
            lblUnitCaption.TabIndex = 6;
            lblUnitCaption.Text = "الوحدة";
            lblUnitCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQtyCaption
            // 
            lblQtyCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblQtyCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblQtyCaption.Location = new Point(658, 6);
            lblQtyCaption.Name = "lblQtyCaption";
            lblQtyCaption.Size = new Size(116, 22);
            lblQtyCaption.TabIndex = 8;
            lblQtyCaption.Text = "الكمية";
            lblQtyCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPriceCaption
            // 
            lblPriceCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblPriceCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblPriceCaption.Location = new Point(532, 6);
            lblPriceCaption.Name = "lblPriceCaption";
            lblPriceCaption.Size = new Size(116, 22);
            lblPriceCaption.TabIndex = 10;
            lblPriceCaption.Text = "سعر التكلفة:";
            lblPriceCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDiscountCaption
            // 
            lblDiscountCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblDiscountCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblDiscountCaption.Location = new Point(416, 6);
            lblDiscountCaption.Name = "lblDiscountCaption";
            lblDiscountCaption.Size = new Size(106, 22);
            lblDiscountCaption.TabIndex = 12;
            lblDiscountCaption.Text = "الخصم";
            lblDiscountCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblExpiryCaption
            // 
            lblExpiryCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblExpiryCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblExpiryCaption.Location = new Point(209, 6);
            lblExpiryCaption.Name = "lblExpiryCaption";
            lblExpiryCaption.Size = new Size(197, 22);
            lblExpiryCaption.TabIndex = 14;
            lblExpiryCaption.Text = "تاريخ الانتهاء";
            lblExpiryCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTotalCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblTotalCaption.Location = new Point(61, 6);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(142, 22);
            lblTotalCaption.TabIndex = 16;
            lblTotalCaption.Text = "الإجمالي";
            lblTotalCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLineTotal
            // 
            lblLineTotal.BackColor = Color.White;
            lblLineTotal.BorderStyle = BorderStyle.FixedSingle;
            lblLineTotal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblLineTotal.ForeColor = Color.FromArgb(33, 37, 41);
            lblLineTotal.Location = new Point(61, 31);
            lblLineTotal.Name = "lblLineTotal";
            lblLineTotal.Size = new Size(142, 34);
            lblLineTotal.TabIndex = 17;
            lblLineTotal.Text = "0.00";
            lblLineTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbItems
            // 
            gbItems.BackColor = Color.FromArgb(170, 220, 170);
            gbItems.Controls.Add(dgvItems);
            gbItems.Controls.Add(pnlItemActions);
            gbItems.Dock = DockStyle.Fill;
            gbItems.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbItems.Location = new Point(0, 403);
            gbItems.Name = "gbItems";
            gbItems.Padding = new Padding(6, 4, 6, 6);
            gbItems.Size = new Size(1688, 273);
            gbItems.TabIndex = 4;
            gbItems.TabStop = false;
            gbItems.Text = "الأصناف";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
            dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvItems.ColumnHeadersHeight = 45;
            dgvItems.ContextMenuStrip = cmsGridContext;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvItems.DefaultCellStyle = dataGridViewCellStyle3;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.GridColor = Color.FromArgb(205, 225, 205);
            dgvItems.Location = new Point(6, 81);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 62;
            dgvItems.RowTemplate.Height = 32;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(1676, 186);
            dgvItems.TabIndex = 0;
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
            tsmiEditRow.Click += btnEditRow_Click;
            // 
            // tsmiCancelEdit
            // 
            tsmiCancelEdit.Enabled = false;
            tsmiCancelEdit.Name = "tsmiCancelEdit";
            tsmiCancelEdit.Size = new Size(212, 32);
            tsmiCancelEdit.Text = "↩️ إلغاء التعديل";
            tsmiCancelEdit.Click += btnCancelLine_Click;
            // 
            // tsmiDeleteRow
            // 
            tsmiDeleteRow.Name = "tsmiDeleteRow";
            tsmiDeleteRow.Size = new Size(212, 32);
            tsmiDeleteRow.Text = "🗑️ حذف السطر";
            tsmiDeleteRow.Click += btnDeleteRow_Click;
            // 
            // pnlItemActions
            // 
            pnlItemActions.BackColor = Color.FromArgb(170, 220, 170);
            pnlItemActions.Controls.Add(flpItemActions);
            pnlItemActions.Dock = DockStyle.Top;
            pnlItemActions.Location = new Point(6, 29);
            pnlItemActions.Name = "pnlItemActions";
            pnlItemActions.Size = new Size(1676, 52);
            pnlItemActions.TabIndex = 0;
            // 
            // flpItemActions
            // 
            flpItemActions.BackColor = Color.FromArgb(170, 220, 170);
            flpItemActions.Controls.Add(btnAddLine);
            flpItemActions.Controls.Add(btnEditRow);
            flpItemActions.Controls.Add(btnDeleteRow);
            flpItemActions.Controls.Add(btnCancelLine);
            flpItemActions.Dock = DockStyle.Fill;
            flpItemActions.Location = new Point(0, 0);
            flpItemActions.Name = "flpItemActions";
            flpItemActions.Padding = new Padding(6);
            flpItemActions.Size = new Size(1676, 52);
            flpItemActions.TabIndex = 0;
            flpItemActions.WrapContents = false;
            // 
            // gbTotals
            // 
            gbTotals.BackColor = Color.FromArgb(170, 220, 170);
            gbTotals.Controls.Add(txtNotes);
            gbTotals.Controls.Add(tableLayoutPanel2);
            gbTotals.Dock = DockStyle.Bottom;
            gbTotals.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbTotals.Location = new Point(0, 676);
            gbTotals.Name = "gbTotals";
            gbTotals.Padding = new Padding(8, 4, 8, 6);
            gbTotals.Size = new Size(1688, 212);
            gbTotals.TabIndex = 0;
            gbTotals.TabStop = false;
            gbTotals.Text = "الإجماليات";
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.White;
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Font = new Font("Tahoma", 10F);
            txtNotes.Location = new Point(8, 29);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "ملاحظات اختيارية...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(1205, 177);
            txtNotes.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(170, 220, 170);
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 194F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(lblSubTotal, 0, 0);
            tableLayoutPanel2.Controls.Add(lblSubTotalVal, 1, 0);
            tableLayoutPanel2.Controls.Add(lblInvoiceDiscount, 0, 2);
            tableLayoutPanel2.Controls.Add(numInvoiceDiscount, 1, 2);
            tableLayoutPanel2.Controls.Add(lblTotal, 0, 3);
            tableLayoutPanel2.Controls.Add(lblTotalVal, 1, 3);
            tableLayoutPanel2.Controls.Add(lblPaid, 0, 4);
            tableLayoutPanel2.Controls.Add(txtPaid, 1, 4);
            tableLayoutPanel2.Controls.Add(lblDue, 0, 5);
            tableLayoutPanel2.Controls.Add(lblDueVal, 1, 5);
            tableLayoutPanel2.Dock = DockStyle.Right;
            tableLayoutPanel2.Location = new Point(1213, 29);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.Size = new Size(467, 177);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // lblSubTotal
            // 
            lblSubTotal.AutoSize = true;
            lblSubTotal.Dock = DockStyle.Fill;
            lblSubTotal.Font = new Font("Tahoma", 10F);
            lblSubTotal.Location = new Point(276, 0);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(188, 32);
            lblSubTotal.TabIndex = 0;
            lblSubTotal.Text = "المجموع الفرعي:";
            lblSubTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubTotalVal
            // 
            lblSubTotalVal.Dock = DockStyle.Fill;
            lblSubTotalVal.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblSubTotalVal.ForeColor = Color.FromArgb(33, 37, 41);
            lblSubTotalVal.Location = new Point(3, 0);
            lblSubTotalVal.Name = "lblSubTotalVal";
            lblSubTotalVal.Size = new Size(267, 32);
            lblSubTotalVal.TabIndex = 1;
            lblSubTotalVal.Text = "0.00";
            lblSubTotalVal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInvoiceDiscount
            // 
            lblInvoiceDiscount.AutoSize = true;
            lblInvoiceDiscount.Dock = DockStyle.Fill;
            lblInvoiceDiscount.Font = new Font("Tahoma", 10F);
            lblInvoiceDiscount.Location = new Point(276, 32);
            lblInvoiceDiscount.Name = "lblInvoiceDiscount";
            lblInvoiceDiscount.Size = new Size(188, 39);
            lblInvoiceDiscount.TabIndex = 4;
            lblInvoiceDiscount.Text = "خصم الفاتورة:";
            lblInvoiceDiscount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numInvoiceDiscount
            // 
            numInvoiceDiscount.BackColor = Color.White;
            numInvoiceDiscount.DecimalPlaces = 2;
            numInvoiceDiscount.Dock = DockStyle.Fill;
            numInvoiceDiscount.Font = new Font("Tahoma", 10F);
            numInvoiceDiscount.Location = new Point(3, 35);
            numInvoiceDiscount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numInvoiceDiscount.Name = "numInvoiceDiscount";
            numInvoiceDiscount.Size = new Size(267, 32);
            numInvoiceDiscount.TabIndex = 5;
            numInvoiceDiscount.ValueChanged += numInvoiceDiscount_ValueChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(276, 71);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(188, 31);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "الإجمالي النهائي:";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalVal
            // 
            lblTotalVal.Dock = DockStyle.Fill;
            lblTotalVal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblTotalVal.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalVal.Location = new Point(3, 71);
            lblTotalVal.Name = "lblTotalVal";
            lblTotalVal.Size = new Size(267, 31);
            lblTotalVal.TabIndex = 7;
            lblTotalVal.Text = "0.00";
            lblTotalVal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.Dock = DockStyle.Fill;
            lblPaid.Font = new Font("Tahoma", 10F);
            lblPaid.Location = new Point(276, 102);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(188, 31);
            lblPaid.TabIndex = 8;
            lblPaid.Text = "المبلغ المدفوع:";
            lblPaid.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPaid
            // 
            txtPaid.BackColor = Color.White;
            txtPaid.Dock = DockStyle.Fill;
            txtPaid.Font = new Font("Tahoma", 10F);
            txtPaid.Location = new Point(3, 105);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(267, 32);
            txtPaid.TabIndex = 9;
            txtPaid.Text = "0";
            txtPaid.TextChanged += txtPaid_TextChanged;
            // 
            // lblDue
            // 
            lblDue.AutoSize = true;
            lblDue.Dock = DockStyle.Fill;
            lblDue.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblDue.Location = new Point(276, 133);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(188, 44);
            lblDue.TabIndex = 10;
            lblDue.Text = "المبلغ المتبقي:";
            lblDue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDueVal
            // 
            lblDueVal.Dock = DockStyle.Bottom;
            lblDueVal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblDueVal.ForeColor = Color.FromArgb(33, 37, 41);
            lblDueVal.Location = new Point(3, 141);
            lblDueVal.Name = "lblDueVal";
            lblDueVal.Size = new Size(267, 36);
            lblDueVal.TabIndex = 11;
            lblDueVal.Text = "0.00";
            lblDueVal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblQuickInfo
            // 
            lblQuickInfo.BackColor = Color.FromArgb(170, 220, 170);
            lblQuickInfo.BorderStyle = BorderStyle.FixedSingle;
            lblQuickInfo.Dock = DockStyle.Bottom;
            lblQuickInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblQuickInfo.ForeColor = Color.FromArgb(14, 82, 52);
            lblQuickInfo.Location = new Point(0, 888);
            lblQuickInfo.Name = "lblQuickInfo";
            lblQuickInfo.Padding = new Padding(8, 6, 8, 6);
            lblQuickInfo.Size = new Size(1688, 41);
            lblQuickInfo.TabIndex = 12;
            lblQuickInfo.Text = "عدد الأصناف: 0 | إجمالي الكمية: 0 | الإجمالي: 0.00 | المدفوع: 0.00 | المتبقي: 0.00";
            lblQuickInfo.TextAlign = ContentAlignment.MiddleCenter;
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
            tlpRoot.Size = new Size(1688, 929);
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
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1688, 929);
            pnlContent.TabIndex = 0;
            // 
            // frmAddUpdatePurchaseInvoice
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(1688, 929);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = true;
            MinimizeBox = true;
            Name = "frmAddUpdatePurchaseInvoice";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "فاتورة مشتريات جديدة";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            gbToolbar.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            gbInvoiceInfo.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tlpSupplierPicker.ResumeLayout(false);
            tlpSupplierPicker.PerformLayout();
            pnlWarehouseDefault.ResumeLayout(false);
            pnlWarehouseDefault.PerformLayout();
            flpPaymentType.ResumeLayout(false);
            flpPaymentType.PerformLayout();
            pnlCashBoxDefault.ResumeLayout(false);
            pnlCashBoxDefault.PerformLayout();
            gbEntry.ResumeLayout(false);
            pnlEntry.ResumeLayout(false);
            pnlEntry.PerformLayout();
            gbItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            cmsGridContext.ResumeLayout(false);
            pnlItemActions.ResumeLayout(false);
            flpItemActions.ResumeLayout(false);
            flpItemActions.PerformLayout();
            gbTotals.ResumeLayout(false);
            gbTotals.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).EndInit();
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.FlowLayoutPanel pnlToolbar;
        private System.Windows.Forms.GroupBox gbInvoiceInfo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox gbEntry;
        private System.Windows.Forms.Panel pnlEntry;
        private System.Windows.Forms.Label lblBarcodeCaption, lblItemCodeCaption, lblProductCaption, lblUnitCaption, lblQtyCaption, lblPriceCaption, lblDiscountCaption, lblExpiryCaption, lblTotalCaption, lblProductName, lblLineTotal;
        private System.Windows.Forms.TextBox txtBarcode, txtItemCode, txtQuantity, txtDiscount;
        private System.Windows.Forms.ComboBox cmbUnit, cmbPrice;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.GroupBox gbItems;
        private System.Windows.Forms.GroupBox gbTotals;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label lblInvoiceNoLabel, lblDate, lblStatus, lblSupplier, lblWarehouse, lblPaymentType, lblSubTotal, lblSubTotalVal, lblInvoiceDiscount, lblTotal, lblTotalVal, lblPaid, lblDue, lblDueVal;
        private System.Windows.Forms.Label lblCashBox, lblSupplierInvoiceNo;
        private System.Windows.Forms.TextBox txtInvoiceNo, txtSupplierInvoiceNo;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbWarehouse, cmbCashBox;
        private System.Windows.Forms.Panel pnlWarehouseDefault, pnlCashBoxDefault;
        private System.Windows.Forms.CheckBox chkDefaultWarehouse, chkDefaultCashBox;
        private System.Windows.Forms.FlowLayoutPanel flpPaymentType;
        private System.Windows.Forms.RadioButton rbtnPaymentTypeCash, rbtnPaymentTypeCredit, rbtnPaymentTypeMixed;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.NumericUpDown numInvoiceDiscount;
        private SalesSystem.Desktop.Controls.Common.MoneyTextBox txtPaid;
        private System.Windows.Forms.Button btnSaveDraft, btnPost, btnCancelInvoice, btnPrintA4, btnClose;
        private System.Windows.Forms.Button btnAddLine, btnEditRow, btnDeleteRow, btnCancelLine;
        private System.Windows.Forms.Panel pnlItemActions;
        private System.Windows.Forms.FlowLayoutPanel flpItemActions;
        private System.Windows.Forms.ContextMenuStrip cmsGridContext;
        private System.Windows.Forms.ToolStripMenuItem tsmiEditRow, tsmiCancelEdit, tsmiDeleteRow;
        private System.Windows.Forms.Label lblModeDoc;
        private System.Windows.Forms.RadioButton rbtnModePurchase, rbtnModeReturn;
        private System.Windows.Forms.Button btnPickInvoice;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Label lblQuickInfo;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TableLayoutPanel tlpSupplierPicker;
        private System.Windows.Forms.TextBox txtSelectedSupplier;
        private System.Windows.Forms.TextBox txtSupplierId;
        private System.Windows.Forms.Button btnPickSupplier;
    }
}
