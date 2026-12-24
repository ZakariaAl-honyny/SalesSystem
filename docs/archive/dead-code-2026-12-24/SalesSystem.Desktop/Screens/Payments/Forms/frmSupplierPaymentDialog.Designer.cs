namespace SalesSystem.Desktop.Screens.Payments.Forms
{
    partial class frmSupplierPaymentDialog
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
            gbPaymentInfo = new GroupBox();
            tlpInfo = new TableLayoutPanel();
            lblPaymentNoReq = new Label();
            lblPaymentNo = new Label();
            txtPaymentNo = new TextBox();
            lblSupplierReq = new Label();
            lblSupplier = new Label();
            tlpSupplierPicker = new TableLayoutPanel();
            txtSelectedSupplier = new TextBox();
            btnPickSupplier = new Button();
            lblBalance = new Label();
            lblBalanceVal = new Label();
            lblInvoice = new Label();
            cmbInvoice = new ComboBox();
            lblAmountReq = new Label();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            lblCashBoxReq = new Label();
            lblCashBox = new Label();
            pnlCashBoxDefault = new Panel();
            cmbCashBox = new ComboBox();
            chkDefaultCashBox = new CheckBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            flpToolbar = new FlowLayoutPanel();
            btnSave = new Button();
            btnNew = new Button();
            btnCancel = new Button();
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            toolTip1 = new ToolTip(components);
            liveTip = new ToolTip(components);
            errorProvider = new ErrorProvider(components);
            gbPaymentInfo.SuspendLayout();
            tlpInfo.SuspendLayout();
            tlpSupplierPicker.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            pnlCashBoxDefault.SuspendLayout();
            gbToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // gbPaymentInfo
            // 
            gbPaymentInfo.BackColor = Color.FromArgb(170, 220, 170);
            gbPaymentInfo.Controls.Add(tlpInfo);
            gbPaymentInfo.Dock = DockStyle.Fill;
            gbPaymentInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbPaymentInfo.ForeColor = Color.FromArgb(33, 37, 41);
            gbPaymentInfo.Location = new Point(0, 127);
            gbPaymentInfo.Margin = new Padding(0);
            gbPaymentInfo.Name = "gbPaymentInfo";
            gbPaymentInfo.Padding = new Padding(12, 6, 12, 8);
            gbPaymentInfo.Size = new Size(640, 511);
            gbPaymentInfo.TabIndex = 0;
            gbPaymentInfo.TabStop = false;
            gbPaymentInfo.Text = "بيانات السند";
            // 
            // tlpInfo
            // 
            tlpInfo.BackColor = Color.FromArgb(170, 220, 170);
            tlpInfo.ColumnCount = 2;
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInfo.Controls.Add(lblPaymentNoReq, 0, 0);
            tlpInfo.Controls.Add(lblPaymentNo, 0, 0);
            tlpInfo.Controls.Add(txtPaymentNo, 1, 0);
            tlpInfo.Controls.Add(lblSupplierReq, 0, 1);
            tlpInfo.Controls.Add(lblSupplier, 0, 1);
            tlpInfo.Controls.Add(tlpSupplierPicker, 1, 1);
            tlpInfo.Controls.Add(lblBalance, 0, 2);
            tlpInfo.Controls.Add(lblBalanceVal, 1, 2);
            tlpInfo.Controls.Add(lblInvoice, 0, 3);
            tlpInfo.Controls.Add(cmbInvoice, 1, 3);
            tlpInfo.Controls.Add(lblAmountReq, 0, 4);
            tlpInfo.Controls.Add(lblAmount, 0, 4);
            tlpInfo.Controls.Add(numAmount, 1, 4);
            tlpInfo.Controls.Add(lblCashBoxReq, 0, 5);
            tlpInfo.Controls.Add(lblCashBox, 0, 5);
            tlpInfo.Controls.Add(pnlCashBoxDefault, 1, 5);
            tlpInfo.Controls.Add(lblDate, 0, 6);
            tlpInfo.Controls.Add(dtpDate, 1, 6);
            tlpInfo.Controls.Add(lblNotes, 0, 7);
            tlpInfo.Controls.Add(txtNotes, 1, 7);
            tlpInfo.Dock = DockStyle.Fill;
            tlpInfo.Location = new Point(12, 31);
            tlpInfo.Margin = new Padding(0);
            tlpInfo.Name = "tlpInfo";
            tlpInfo.RowCount = 8;
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpInfo.Size = new Size(616, 472);
            tlpInfo.TabIndex = 0;
            // 
            // lblPaymentNoReq
            // 
            lblPaymentNoReq.AutoSize = true;
            lblPaymentNoReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblPaymentNoReq.ForeColor = Color.Red;
            lblPaymentNoReq.Location = new Point(420, 0);
            lblPaymentNoReq.Name = "lblPaymentNoReq";
            lblPaymentNoReq.Size = new Size(23, 24);
            lblPaymentNoReq.TabIndex = 20;
            lblPaymentNoReq.Text = "*";
            // 
            // lblPaymentNo
            // 
            lblPaymentNo.Dock = DockStyle.Fill;
            lblPaymentNo.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentNo.ForeColor = Color.FromArgb(33, 37, 41);
            lblPaymentNo.Location = new Point(450, 0);
            lblPaymentNo.Margin = new Padding(4, 0, 4, 0);
            lblPaymentNo.Name = "lblPaymentNo";
            lblPaymentNo.Size = new Size(162, 46);
            lblPaymentNo.TabIndex = 0;
            lblPaymentNo.Text = "رقم السند:";
            lblPaymentNo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPaymentNo
            // 
            txtPaymentNo.BackColor = Color.White;
            txtPaymentNo.Dock = DockStyle.Fill;
            txtPaymentNo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPaymentNo.Location = new Point(450, 54);
            txtPaymentNo.Margin = new Padding(4, 8, 4, 6);
            txtPaymentNo.Name = "txtPaymentNo";
            txtPaymentNo.Size = new Size(162, 32);
            txtPaymentNo.TabIndex = 1;
            txtPaymentNo.TextAlign = HorizontalAlignment.Right;
            // 
            // lblSupplierReq
            // 
            lblSupplierReq.AutoSize = true;
            lblSupplierReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblSupplierReq.ForeColor = Color.Red;
            lblSupplierReq.Location = new Point(590, 92);
            lblSupplierReq.Name = "lblSupplierReq";
            lblSupplierReq.Size = new Size(23, 24);
            lblSupplierReq.TabIndex = 21;
            lblSupplierReq.Text = "*";
            // 
            // lblSupplier
            // 
            lblSupplier.Dock = DockStyle.Fill;
            lblSupplier.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSupplier.ForeColor = Color.FromArgb(33, 37, 41);
            lblSupplier.Location = new Point(4, 46);
            lblSupplier.Margin = new Padding(4, 0, 4, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(438, 46);
            lblSupplier.TabIndex = 2;
            lblSupplier.Text = "المورد:";
            lblSupplier.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpSupplierPicker
            // 
            tlpSupplierPicker.BackColor = Color.FromArgb(170, 220, 170);
            tlpSupplierPicker.ColumnCount = 2;
            tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlpSupplierPicker.Controls.Add(txtSelectedSupplier, 0, 0);
            tlpSupplierPicker.Controls.Add(btnPickSupplier, 1, 0);
            tlpSupplierPicker.Dock = DockStyle.Fill;
            tlpSupplierPicker.Location = new Point(4, 100);
            tlpSupplierPicker.Margin = new Padding(4, 8, 4, 6);
            tlpSupplierPicker.Name = "tlpSupplierPicker";
            tlpSupplierPicker.RowCount = 1;
            tlpSupplierPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSupplierPicker.Size = new Size(438, 32);
            tlpSupplierPicker.TabIndex = 3;
            // 
            // txtSelectedSupplier
            // 
            txtSelectedSupplier.BackColor = Color.White;
            txtSelectedSupplier.BorderStyle = BorderStyle.FixedSingle;
            txtSelectedSupplier.Dock = DockStyle.Fill;
            txtSelectedSupplier.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSelectedSupplier.ForeColor = Color.FromArgb(33, 37, 41);
            txtSelectedSupplier.Location = new Point(125, 0);
            txtSelectedSupplier.Margin = new Padding(0);
            txtSelectedSupplier.Name = "txtSelectedSupplier";
            txtSelectedSupplier.ReadOnly = true;
            txtSelectedSupplier.Size = new Size(313, 32);
            txtSelectedSupplier.TabIndex = 0;
            txtSelectedSupplier.TabStop = false;
            txtSelectedSupplier.TextAlign = HorizontalAlignment.Right;
            // 
            // btnPickSupplier
            // 
            btnPickSupplier.BackColor = Color.FromArgb(23, 162, 184);
            btnPickSupplier.Cursor = Cursors.Hand;
            btnPickSupplier.Dock = DockStyle.Fill;
            btnPickSupplier.FlatAppearance.BorderSize = 0;
            btnPickSupplier.FlatStyle = FlatStyle.Flat;
            btnPickSupplier.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnPickSupplier.ForeColor = Color.White;
            btnPickSupplier.Location = new Point(0, 0);
            btnPickSupplier.Margin = new Padding(4, 0, 0, 0);
            btnPickSupplier.Name = "btnPickSupplier";
            btnPickSupplier.Size = new Size(121, 32);
            btnPickSupplier.TabIndex = 1;
            btnPickSupplier.Text = "✅ اختيار مورد";
            btnPickSupplier.UseVisualStyleBackColor = false;
            btnPickSupplier.Click += btnPickSupplier_Click;
            // 
            // lblBalance
            // 
            lblBalance.Dock = DockStyle.Fill;
            lblBalance.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBalance.ForeColor = Color.FromArgb(33, 37, 41);
            lblBalance.Location = new Point(450, 138);
            lblBalance.Margin = new Padding(4, 0, 4, 0);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(162, 46);
            lblBalance.TabIndex = 4;
            lblBalance.Text = "الرصيد الحالي:";
            lblBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBalanceVal
            // 
            lblBalanceVal.Dock = DockStyle.Fill;
            lblBalanceVal.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBalanceVal.ForeColor = Color.FromArgb(13, 110, 253);
            lblBalanceVal.Location = new Point(4, 138);
            lblBalanceVal.Margin = new Padding(4, 0, 4, 0);
            lblBalanceVal.Name = "lblBalanceVal";
            lblBalanceVal.Size = new Size(438, 46);
            lblBalanceVal.TabIndex = 5;
            lblBalanceVal.Text = "—";
            lblBalanceVal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInvoice
            // 
            lblInvoice.Dock = DockStyle.Fill;
            lblInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInvoice.ForeColor = Color.FromArgb(33, 37, 41);
            lblInvoice.Location = new Point(450, 184);
            lblInvoice.Margin = new Padding(4, 0, 4, 0);
            lblInvoice.Name = "lblInvoice";
            lblInvoice.Size = new Size(162, 46);
            lblInvoice.TabIndex = 6;
            lblInvoice.Text = "رقم الفاتورة:";
            lblInvoice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbInvoice
            // 
            cmbInvoice.BackColor = Color.White;
            cmbInvoice.Dock = DockStyle.Fill;
            cmbInvoice.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInvoice.FlatStyle = FlatStyle.Flat;
            cmbInvoice.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbInvoice.FormattingEnabled = true;
            cmbInvoice.Location = new Point(4, 192);
            cmbInvoice.Margin = new Padding(4, 8, 4, 6);
            cmbInvoice.Name = "cmbInvoice";
            cmbInvoice.Size = new Size(438, 32);
            cmbInvoice.TabIndex = 7;
            // 
            // lblAmountReq
            // 
            lblAmountReq.AutoSize = true;
            lblAmountReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblAmountReq.ForeColor = Color.Red;
            lblAmountReq.Location = new Point(420, 230);
            lblAmountReq.Name = "lblAmountReq";
            lblAmountReq.Size = new Size(23, 24);
            lblAmountReq.TabIndex = 22;
            lblAmountReq.Text = "*";
            // 
            // lblAmount
            // 
            lblAmount.Dock = DockStyle.Fill;
            lblAmount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.ForeColor = Color.FromArgb(33, 37, 41);
            lblAmount.Location = new Point(450, 230);
            lblAmount.Margin = new Padding(4, 0, 4, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(162, 46);
            lblAmount.TabIndex = 8;
            lblAmount.Text = "المبلغ المدفوع:";
            lblAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numAmount
            // 
            numAmount.BackColor = Color.White;
            numAmount.DecimalPlaces = 2;
            numAmount.Dock = DockStyle.Fill;
            numAmount.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numAmount.Location = new Point(450, 284);
            numAmount.Margin = new Padding(4, 8, 4, 6);
            numAmount.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(162, 32);
            numAmount.TabIndex = 9;
            numAmount.TextAlign = HorizontalAlignment.Right;
            numAmount.ThousandsSeparator = true;
            // 
            // lblCashBoxReq
            // 
            lblCashBoxReq.AutoSize = true;
            lblCashBoxReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblCashBoxReq.ForeColor = Color.Red;
            lblCashBoxReq.Location = new Point(590, 322);
            lblCashBoxReq.Name = "lblCashBoxReq";
            lblCashBoxReq.Size = new Size(23, 24);
            lblCashBoxReq.TabIndex = 23;
            lblCashBoxReq.Text = "*";
            // 
            // lblCashBox
            // 
            lblCashBox.Dock = DockStyle.Fill;
            lblCashBox.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashBox.ForeColor = Color.FromArgb(33, 37, 41);
            lblCashBox.Location = new Point(4, 276);
            lblCashBox.Margin = new Padding(4, 0, 4, 0);
            lblCashBox.Name = "lblCashBox";
            lblCashBox.Size = new Size(438, 46);
            lblCashBox.TabIndex = 10;
            lblCashBox.Text = "الصندوق:";
            lblCashBox.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlCashBoxDefault
            // 
            pnlCashBoxDefault.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlCashBoxDefault.BackColor = Color.FromArgb(170, 220, 170);
            pnlCashBoxDefault.Controls.Add(cmbCashBox);
            pnlCashBoxDefault.Controls.Add(chkDefaultCashBox);
            pnlCashBoxDefault.Location = new Point(4, 362);
            pnlCashBoxDefault.Margin = new Padding(4, 8, 4, 6);
            pnlCashBoxDefault.Name = "pnlCashBoxDefault";
            pnlCashBoxDefault.Size = new Size(438, 32);
            pnlCashBoxDefault.TabIndex = 11;
            // 
            // cmbCashBox
            // 
            cmbCashBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCashBox.BackColor = Color.White;
            cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCashBox.FlatStyle = FlatStyle.Flat;
            cmbCashBox.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCashBox.FormattingEnabled = true;
            cmbCashBox.Location = new Point(104, 0);
            cmbCashBox.Name = "cmbCashBox";
            cmbCashBox.Size = new Size(334, 32);
            cmbCashBox.TabIndex = 11;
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
            chkDefaultCashBox.TabIndex = 16;
            chkDefaultCashBox.Text = "افتراضي";
            toolTip1.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
            chkDefaultCashBox.UseVisualStyleBackColor = false;
            // 
            // lblDate
            // 
            lblDate.Dock = DockStyle.Fill;
            lblDate.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(33, 37, 41);
            lblDate.Location = new Point(450, 432);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(162, 20);
            lblDate.TabIndex = 12;
            lblDate.Text = "التاريخ:";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpDate
            // 
            dtpDate.BackColor = Color.White;
            dtpDate.Dock = DockStyle.Fill;
            dtpDate.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(4, 440);
            dtpDate.Margin = new Padding(4, 8, 4, 6);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(438, 32);
            dtpDate.TabIndex = 13;
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Fill;
            lblNotes.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.FromArgb(33, 37, 41);
            lblNotes.Location = new Point(450, 452);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(162, 20);
            lblNotes.TabIndex = 14;
            lblNotes.Text = "ملاحظات:";
            lblNotes.TextAlign = ContentAlignment.TopRight;
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.White;
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNotes.Location = new Point(4, 460);
            txtNotes.Margin = new Padding(4, 8, 4, 8);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(438, 4);
            txtNotes.TabIndex = 15;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Top;
            lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Margin = new Padding(0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(640, 46);
            lblMode.TabIndex = 2;
            lblMode.Text = "سند صرف مورد";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(flpToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 46);
            gbToolbar.Margin = new Padding(0);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(6, 4, 6, 4);
            gbToolbar.Size = new Size(640, 81);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الشاشة";
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(btnSave);
            flpToolbar.Controls.Add(btnNew);
            flpToolbar.Controls.Add(btnCancel);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.FlowDirection = FlowDirection.RightToLeft;
            flpToolbar.Location = new Point(6, 29);
            flpToolbar.Margin = new Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(6, 0, 6, 0);
            flpToolbar.Size = new Size(628, 48);
            flpToolbar.TabIndex = 0;
            flpToolbar.WrapContents = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(25, 135, 84);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(10, 4);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 حفظ السند (F4)";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(13, 110, 253);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(158, 4);
            btnNew.Margin = new Padding(4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(136, 40);
            btnNew.TabIndex = 1;
            btnNew.Text = "🆕 جديد";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(302, 4);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 40);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "✖ إلغاء (Esc)";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = Color.FromArgb(170, 220, 170);
            tlpRoot.ColumnCount = 3;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 640F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoot.Controls.Add(pnlContent, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(763, 638);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(gbPaymentInfo);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(lblMode);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(62, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(640, 638);
            pnlContent.TabIndex = 0;
            // 
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 300;
            toolTip1.BackColor = Color.White;
            toolTip1.ForeColor = Color.Black;
            // 
            // liveTip
            // 
            liveTip.AutomaticDelay = 300;
            liveTip.BackColor = Color.White;
            liveTip.ForeColor = Color.Black;
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.RightToLeft = true;
            // 
            // frmSupplierPaymentDialog
            // 
            AcceptButton = btnSave;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            CancelButton = btnCancel;
            ClientSize = new Size(763, 638);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Margin = new Padding(4);
            MinimumSize = new Size(640, 638);
            Name = "frmSupplierPaymentDialog";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "سند صرف جديد";
            gbPaymentInfo.ResumeLayout(false);
            tlpInfo.ResumeLayout(false);
            tlpInfo.PerformLayout();
            tlpSupplierPicker.ResumeLayout(false);
            tlpSupplierPicker.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            pnlCashBoxDefault.ResumeLayout(false);
            pnlCashBoxDefault.PerformLayout();
            gbToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox gbPaymentInfo;
        private System.Windows.Forms.TableLayoutPanel tlpInfo;
        private System.Windows.Forms.Label lblPaymentNo, lblSupplier, lblBalance, lblBalanceVal, lblInvoice, lblAmount, lblCashBox, lblDate, lblNotes;
        private System.Windows.Forms.TextBox txtPaymentNo, txtNotes;
        private System.Windows.Forms.TableLayoutPanel tlpSupplierPicker;
        private System.Windows.Forms.TextBox txtSelectedSupplier;
        private System.Windows.Forms.Button btnPickSupplier;
        private System.Windows.Forms.ComboBox cmbInvoice, cmbCashBox;
        private System.Windows.Forms.Panel pnlCashBoxDefault;
        private System.Windows.Forms.CheckBox chkDefaultCashBox;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private Label lblMode;
        private GroupBox gbToolbar;
        private FlowLayoutPanel flpToolbar;
        private Button btnSave, btnNew, btnCancel;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip liveTip;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblPaymentNoReq;
        private System.Windows.Forms.Label lblSupplierReq;
        private System.Windows.Forms.Label lblAmountReq;
        private System.Windows.Forms.Label lblCashBoxReq;
    }
}
