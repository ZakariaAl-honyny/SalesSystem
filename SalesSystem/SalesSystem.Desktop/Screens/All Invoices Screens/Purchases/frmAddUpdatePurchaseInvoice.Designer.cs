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
        //   • لوحة «إضافة صنف» هي المكوّن المشترك ctrlLineEntryPanel (TASK-014 · بيت واحد): يعلن حقوله
        //     وزرّيه في مصمّمه ويُلبس ثيمه بنفسه، فلا يُضبط له لون هنا.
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
            btnRemoveItem = new Button();
            rbtnModePurchase = new RadioButton();
            rbtnModeReturn = new RadioButton();
            btnPickInvoice = new Button();
            lblModeDoc = new Label();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            pnlToolbar = new FlowLayoutPanel();
            gbInvoiceInfo = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblInvoiceNoLabel = new Label();
            txtInvoiceNo = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblStatus = new Label();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblWarehouse = new Label();
            cmbWarehouse = new ComboBox();
            lblPaymentType = new Label();
            cmbPaymentType = new ComboBox();
            lblCashBox = new Label();
            cmbCashBox = new ComboBox();
            lblSupplierInvoiceNo = new Label();
            txtSupplierInvoiceNo = new TextBox();
            ctrlLineEntry = new SalesSystem.Desktop.Controls.Common.ctrlLineEntryPanel();
            gbItems = new GroupBox();
            dgvItems = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            gbToolbar.SuspendLayout();
            pnlToolbar.SuspendLayout();
            gbInvoiceInfo.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            gbItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            gbTotals.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).BeginInit();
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
            btnSaveDraft.BackColor = Color.FromArgb(13, 110, 253);
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnSaveDraft.ForeColor = Color.White;
            btnSaveDraft.Location = new Point(887, 0);
            btnSaveDraft.Margin = new Padding(0, 0, 8, 0);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Size = new Size(140, 36);
            btnSaveDraft.TabIndex = 0;
            btnSaveDraft.Text = "حفظ مسودة (F3)";
            toolTip.SetToolTip(btnSaveDraft, "حفظ الفاتورة كمسودة — F3");
            btnSaveDraft.UseVisualStyleBackColor = false;
            btnSaveDraft.Click += btnSaveDraft_Click;
            // 
            // btnPost
            // 
            btnPost.BackColor = Color.FromArgb(25, 135, 84);
            btnPost.FlatStyle = FlatStyle.Flat;
            btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(739, 0);
            btnPost.Margin = new Padding(0, 0, 8, 0);
            btnPost.Name = "btnPost";
            btnPost.Size = new Size(140, 36);
            btnPost.TabIndex = 1;
            btnPost.Text = "ترحيل";
            toolTip.SetToolTip(btnPost, "ترحيل الفاتورة وزيادة المخزون — على هذا الزر فقط (F4 مخصّص لمنتقي الأصناف في لوحة الإضافة)");
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
            // 
            // btnCancelInvoice
            // 
            btnCancelInvoice.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelInvoice.FlatStyle = FlatStyle.Flat;
            btnCancelInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancelInvoice.ForeColor = Color.White;
            btnCancelInvoice.Location = new Point(581, 0);
            btnCancelInvoice.Margin = new Padding(0, 0, 8, 0);
            btnCancelInvoice.Name = "btnCancelInvoice";
            btnCancelInvoice.Size = new Size(150, 36);
            btnCancelInvoice.TabIndex = 2;
            btnCancelInvoice.Text = "إلغاء الفاتورة";
            toolTip.SetToolTip(btnCancelInvoice, "إلغاء الفاتورة المرحّلة وعكس أثر المخزون");
            btnCancelInvoice.UseVisualStyleBackColor = false;
            btnCancelInvoice.Click += btnCancelInvoice_Click;
            // 
            // btnPrintA4
            // 
            btnPrintA4.BackColor = Color.FromArgb(23, 162, 184);
            btnPrintA4.FlatStyle = FlatStyle.Flat;
            btnPrintA4.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPrintA4.ForeColor = Color.White;
            btnPrintA4.Location = new Point(453, 0);
            btnPrintA4.Margin = new Padding(0, 0, 8, 0);
            btnPrintA4.Name = "btnPrintA4";
            btnPrintA4.Size = new Size(120, 36);
            btnPrintA4.TabIndex = 3;
            btnPrintA4.Text = "طباعة A4";
            toolTip.SetToolTip(btnPrintA4, "معاينة وطباعة الفاتورة A4");
            btnPrintA4.UseVisualStyleBackColor = false;
            btnPrintA4.Click += btnPrintA4_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(345, 0);
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 36);
            btnClose.TabIndex = 4;
            btnClose.Text = "إغلاق (Esc)";
            toolTip.SetToolTip(btnClose, "إغلاق الشاشة — Esc");
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.FromArgb(108, 117, 125);
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(197, 0);
            btnRemoveItem.Margin = new Padding(0, 0, 8, 0);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(140, 36);
            btnRemoveItem.TabIndex = 5;
            btnRemoveItem.Text = "حذف السطر (Del)";
            toolTip.SetToolTip(btnRemoveItem, "حذف السطر المحدد من الشبكة — Delete");
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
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
            btnPickInvoice.BackColor = Color.FromArgb(108, 117, 125);
            btnPickInvoice.FlatStyle = FlatStyle.Flat;
            btnPickInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPickInvoice.ForeColor = Color.White;
            btnPickInvoice.Location = new Point(1035, 0);
            btnPickInvoice.Margin = new Padding(0, 0, 8, 0);
            btnPickInvoice.Name = "btnPickInvoice";
            btnPickInvoice.Size = new Size(140, 36);
            btnPickInvoice.TabIndex = 13;
            btnPickInvoice.Text = "اختيار فاتورة";
            toolTip.SetToolTip(btnPickInvoice, "تعبئة المرتجع من فاتورة شراء موجودة (وضع المرتجع)");
            btnPickInvoice.UseVisualStyleBackColor = false;
            btnPickInvoice.Visible = false;
            btnPickInvoice.Click += btnPickInvoice_Click;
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
            lblMode.Size = new Size(1600, 46);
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
            gbToolbar.Size = new Size(1600, 70);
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
            pnlToolbar.Controls.Add(btnSaveDraft);
            pnlToolbar.Controls.Add(btnPost);
            pnlToolbar.Controls.Add(btnCancelInvoice);
            pnlToolbar.Controls.Add(btnPrintA4);
            pnlToolbar.Controls.Add(btnClose);
            pnlToolbar.Controls.Add(btnRemoveItem);
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Location = new Point(8, 31);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1584, 33);
            pnlToolbar.TabIndex = 0;
            pnlToolbar.WrapContents = false;
            // 
            // gbInvoiceInfo
            // 
            gbInvoiceInfo.BackColor = Color.FromArgb(170, 220, 170);
            gbInvoiceInfo.Controls.Add(tableLayoutPanel1);
            gbInvoiceInfo.Dock = DockStyle.Top;
            gbInvoiceInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbInvoiceInfo.Location = new Point(0, 116);
            gbInvoiceInfo.Name = "gbInvoiceInfo";
            gbInvoiceInfo.Padding = new Padding(8, 4, 8, 6);
            gbInvoiceInfo.Size = new Size(1600, 168);
            gbInvoiceInfo.TabIndex = 0;
            gbInvoiceInfo.TabStop = false;
            gbInvoiceInfo.Text = "بيانات الفاتورة";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(170, 220, 170);
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel1.Controls.Add(lblInvoiceNoLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(txtInvoiceNo, 1, 0);
            tableLayoutPanel1.Controls.Add(lblDate, 2, 0);
            tableLayoutPanel1.Controls.Add(dtpDate, 3, 0);
            tableLayoutPanel1.Controls.Add(lblStatus, 5, 0);
            tableLayoutPanel1.Controls.Add(lblSupplier, 0, 1);
            tableLayoutPanel1.Controls.Add(cmbSupplier, 1, 1);
            tableLayoutPanel1.Controls.Add(lblWarehouse, 2, 1);
            tableLayoutPanel1.Controls.Add(cmbWarehouse, 3, 1);
            tableLayoutPanel1.Controls.Add(lblPaymentType, 4, 1);
            tableLayoutPanel1.Controls.Add(cmbPaymentType, 5, 1);
            tableLayoutPanel1.Controls.Add(lblCashBox, 0, 2);
            tableLayoutPanel1.Controls.Add(cmbCashBox, 1, 2);
            tableLayoutPanel1.Controls.Add(lblSupplierInvoiceNo, 2, 2);
            tableLayoutPanel1.Controls.Add(txtSupplierInvoiceNo, 3, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(8, 29);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Size = new Size(1584, 133);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblInvoiceNoLabel
            // 
            lblInvoiceNoLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblInvoiceNoLabel.AutoSize = true;
            lblInvoiceNoLabel.Location = new Point(1477, 0);
            lblInvoiceNoLabel.Name = "lblInvoiceNoLabel";
            lblInvoiceNoLabel.Size = new Size(104, 38);
            lblInvoiceNoLabel.TabIndex = 0;
            lblInvoiceNoLabel.Text = "رقم الفاتورة:";
            lblInvoiceNoLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtInvoiceNo.BackColor = System.Drawing.Color.White;
            txtInvoiceNo.BorderStyle = BorderStyle.FixedSingle;
            txtInvoiceNo.Font = new Font("Tahoma", 10F);
            txtInvoiceNo.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            txtInvoiceNo.Location = new Point(1060, 3);
            txtInvoiceNo.MaxLength = 10;
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(411, 32);
            txtInvoiceNo.TabIndex = 1;
            txtInvoiceNo.TextAlign = HorizontalAlignment.Left;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(977, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(77, 24);
            lblDate.TabIndex = 2;
            lblDate.Text = "التاريخ:";
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpDate
            // 
            dtpDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDate.BackColor = Color.White;
            dtpDate.Font = new Font("Tahoma", 10F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(543, 3);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(411, 32);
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
            lblStatus.Size = new Size(424, 38);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "جديد";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSupplier
            // 
            lblSupplier.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(1477, 46);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(104, 24);
            lblSupplier.TabIndex = 5;
            lblSupplier.Text = "المورد:";
            lblSupplier.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbSupplier
            // 
            cmbSupplier.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbSupplier.BackColor = Color.White;
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FlatStyle = FlatStyle.Flat;
            cmbSupplier.Font = new Font("Tahoma", 10F);
            cmbSupplier.Location = new Point(1060, 42);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(411, 32);
            cmbSupplier.TabIndex = 6;
            // 
            // lblWarehouse
            // 
            lblWarehouse.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblWarehouse.AutoSize = true;
            lblWarehouse.Location = new Point(960, 38);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(94, 40);
            lblWarehouse.TabIndex = 7;
            lblWarehouse.Text = "المستودع:";
            lblWarehouse.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbWarehouse.BackColor = Color.White;
            cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouse.FlatStyle = FlatStyle.Flat;
            cmbWarehouse.Font = new Font("Tahoma", 10F);
            cmbWarehouse.Location = new Point(543, 42);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(411, 32);
            cmbWarehouse.TabIndex = 8;
            // 
            // lblPaymentType
            // 
            lblPaymentType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblPaymentType.AutoSize = true;
            lblPaymentType.Location = new Point(433, 38);
            lblPaymentType.Name = "lblPaymentType";
            lblPaymentType.Size = new Size(104, 40);
            lblPaymentType.TabIndex = 9;
            lblPaymentType.Text = "نوع الدفع:";
            lblPaymentType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbPaymentType
            // 
            cmbPaymentType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbPaymentType.BackColor = Color.White;
            cmbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentType.FlatStyle = FlatStyle.Flat;
            cmbPaymentType.Font = new Font("Tahoma", 10F);
            cmbPaymentType.Items.AddRange(new object[] { "نقدي", "آجل", "مختلط" });
            cmbPaymentType.Location = new Point(3, 42);
            cmbPaymentType.Name = "cmbPaymentType";
            cmbPaymentType.Size = new Size(424, 32);
            cmbPaymentType.TabIndex = 10;
            // 
            // lblCashBox
            // 
            lblCashBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblCashBox.AutoSize = true;
            lblCashBox.Location = new Point(1477, 86);
            lblCashBox.Name = "lblCashBox";
            lblCashBox.Size = new Size(104, 24);
            lblCashBox.TabIndex = 11;
            lblCashBox.Text = "الصندوق:";
            lblCashBox.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbCashBox
            // 
            cmbCashBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbCashBox.BackColor = System.Drawing.Color.White;
            cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCashBox.FlatStyle = FlatStyle.Flat;
            cmbCashBox.Font = new Font("Tahoma", 10F);
            cmbCashBox.Location = new Point(1060, 82);
            cmbCashBox.Name = "cmbCashBox";
            cmbCashBox.Size = new Size(411, 32);
            cmbCashBox.TabIndex = 12;
            // 
            // lblSupplierInvoiceNo
            // 
            lblSupplierInvoiceNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSupplierInvoiceNo.AutoSize = true;
            lblSupplierInvoiceNo.Location = new Point(960, 82);
            lblSupplierInvoiceNo.Name = "lblSupplierInvoiceNo";
            lblSupplierInvoiceNo.Size = new Size(94, 40);
            lblSupplierInvoiceNo.TabIndex = 13;
            lblSupplierInvoiceNo.Text = "فاتورة المورد:";
            lblSupplierInvoiceNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSupplierInvoiceNo
            // 
            txtSupplierInvoiceNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSupplierInvoiceNo.BackColor = System.Drawing.Color.White;
            txtSupplierInvoiceNo.BorderStyle = BorderStyle.FixedSingle;
            txtSupplierInvoiceNo.Font = new Font("Tahoma", 10F);
            txtSupplierInvoiceNo.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            txtSupplierInvoiceNo.Location = new Point(543, 82);
            txtSupplierInvoiceNo.MaxLength = 50;
            txtSupplierInvoiceNo.Name = "txtSupplierInvoiceNo";
            txtSupplierInvoiceNo.Size = new Size(411, 32);
            txtSupplierInvoiceNo.TabIndex = 14;
            // 
            // ctrlLineEntry
            // 
            ctrlLineEntry.BackColor = Color.FromArgb(170, 220, 170);
            ctrlLineEntry.Dock = DockStyle.Top;
            ctrlLineEntry.Font = new Font("Tahoma", 10F);
            ctrlLineEntry.Location = new Point(0, 284);
            ctrlLineEntry.Name = "ctrlLineEntry";
            ctrlLineEntry.RightToLeft = RightToLeft.Yes;
            ctrlLineEntry.Size = new Size(1600, 104);
            ctrlLineEntry.TabIndex = 3;
            // 
            // gbItems
            // 
            gbItems.BackColor = Color.FromArgb(170, 220, 170);
            gbItems.Controls.Add(dgvItems);
            gbItems.Dock = DockStyle.Fill;
            gbItems.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbItems.Location = new Point(0, 388);
            gbItems.Name = "gbItems";
            gbItems.Padding = new Padding(6, 4, 6, 6);
            gbItems.Size = new Size(1600, 288);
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
            dgvItems.Location = new Point(6, 29);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 62;
            dgvItems.RowTemplate.Height = 32;
            dgvItems.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvItems.Size = new Size(1588, 253);
            dgvItems.TabIndex = 0;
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
            gbTotals.Size = new Size(1600, 212);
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
            txtNotes.Size = new Size(1204, 177);
            txtNotes.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(170, 220, 170);
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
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
            tableLayoutPanel2.Location = new Point(1212, 29);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel2.Size = new Size(380, 177);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // lblSubTotal
            // 
            lblSubTotal.AutoSize = true;
            lblSubTotal.Dock = DockStyle.Fill;
            lblSubTotal.Font = new Font("Tahoma", 10F);
            lblSubTotal.Location = new Point(233, 0);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(144, 28);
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
            lblSubTotalVal.Size = new Size(224, 28);
            lblSubTotalVal.TabIndex = 1;
            lblSubTotalVal.Text = "0.00";
            lblSubTotalVal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInvoiceDiscount
            // 
            lblInvoiceDiscount.AutoSize = true;
            lblInvoiceDiscount.Dock = DockStyle.Fill;
            lblInvoiceDiscount.Font = new Font("Tahoma", 10F);
            lblInvoiceDiscount.Location = new Point(233, 28);
            lblInvoiceDiscount.Name = "lblInvoiceDiscount";
            lblInvoiceDiscount.Size = new Size(144, 28);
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
            numInvoiceDiscount.Location = new Point(3, 31);
            numInvoiceDiscount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numInvoiceDiscount.Name = "numInvoiceDiscount";
            numInvoiceDiscount.Size = new Size(224, 32);
            numInvoiceDiscount.TabIndex = 5;
            numInvoiceDiscount.ValueChanged += numInvoiceDiscount_ValueChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(233, 56);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(144, 28);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "الإجمالي النهائي:";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalVal
            // 
            lblTotalVal.Dock = DockStyle.Fill;
            lblTotalVal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblTotalVal.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalVal.Location = new Point(3, 56);
            lblTotalVal.Name = "lblTotalVal";
            lblTotalVal.Size = new Size(224, 28);
            lblTotalVal.TabIndex = 7;
            lblTotalVal.Text = "0.00";
            lblTotalVal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.Dock = DockStyle.Fill;
            lblPaid.Font = new Font("Tahoma", 10F);
            lblPaid.Location = new Point(233, 84);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(144, 28);
            lblPaid.TabIndex = 8;
            lblPaid.Text = "المبلغ المدفوع:";
            lblPaid.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPaid
            // 
            txtPaid.BackColor = Color.White;
            txtPaid.Dock = DockStyle.Fill;
            txtPaid.Font = new Font("Tahoma", 10F);
            txtPaid.Location = new Point(3, 87);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(224, 32);
            txtPaid.TabIndex = 9;
            txtPaid.Text = "0";
            txtPaid.TextChanged += txtPaid_TextChanged;
            // 
            // lblDue
            // 
            lblDue.AutoSize = true;
            lblDue.Dock = DockStyle.Fill;
            lblDue.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblDue.Location = new Point(233, 112);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(144, 65);
            lblDue.TabIndex = 10;
            lblDue.Text = "المبلغ المتبقي:";
            lblDue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDueVal
            // 
            lblDueVal.Dock = DockStyle.Fill;
            lblDueVal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblDueVal.ForeColor = Color.FromArgb(33, 37, 41);
            lblDueVal.Location = new Point(3, 112);
            lblDueVal.Name = "lblDueVal";
            lblDueVal.Size = new Size(224, 65);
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
            lblQuickInfo.Size = new Size(1600, 41);
            lblQuickInfo.TabIndex = 12;
            lblQuickInfo.Text = "عدد الأصناف: 0 | إجمالي الكمية: 0 | الإجمالي: 0.00 | المدفوع: 0.00 | المتبقي: 0.00";
            lblQuickInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmAddUpdatePurchaseInvoice
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(1600, 929);
            Controls.Add(gbItems);
            Controls.Add(gbTotals);
            Controls.Add(lblQuickInfo);
            Controls.Add(ctrlLineEntry);
            Controls.Add(gbInvoiceInfo);
            Controls.Add(gbToolbar);
            Controls.Add(lblMode);
            Font = new Font("Tahoma", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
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
            gbItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            gbTotals.ResumeLayout(false);
            gbTotals.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.FlowLayoutPanel pnlToolbar;
        private System.Windows.Forms.GroupBox gbInvoiceInfo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private SalesSystem.Desktop.Controls.Common.ctrlLineEntryPanel ctrlLineEntry;
        private System.Windows.Forms.GroupBox gbItems;
        private System.Windows.Forms.GroupBox gbTotals;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label lblInvoiceNoLabel, lblDate, lblStatus, lblSupplier, lblWarehouse, lblPaymentType, lblSubTotal, lblSubTotalVal, lblInvoiceDiscount, lblTotal, lblTotalVal, lblPaid, lblDue, lblDueVal;
        private System.Windows.Forms.Label lblCashBox, lblSupplierInvoiceNo;
        private System.Windows.Forms.TextBox txtInvoiceNo, txtSupplierInvoiceNo;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbSupplier, cmbWarehouse, cmbPaymentType, cmbCashBox;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.NumericUpDown numInvoiceDiscount;
        private SalesSystem.Desktop.Controls.Common.MoneyTextBox txtPaid;
        private System.Windows.Forms.Button btnRemoveItem, btnSaveDraft, btnPost, btnCancelInvoice, btnPrintA4, btnClose;
        private System.Windows.Forms.Label lblModeDoc;
        private System.Windows.Forms.RadioButton rbtnModePurchase, rbtnModeReturn;
        private System.Windows.Forms.Button btnPickInvoice;
        private System.Windows.Forms.Label lblQuickInfo;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
