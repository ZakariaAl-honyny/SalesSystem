namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

partial class ctrlSupplierPaymentEditor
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

    // ملاحظات المصمّم:
    //   • TASK-089 (المرحلة 2-ب — T2) — عنصر محرّر سند صرف المورد (مورد + صرف) المنقول من frmCashDocumentsMaster.
    //   • RULE-N145: كل حقول T2 الدائمة مُعلنة هنا (لا بناء وقت التشغيل) — ولا حقول مصروف/عكس/مستند أصلي.
    //   • RULE-N134/RULE-N140/RULE-N204: كل لون بالقيمة الحرفية نفسها التي يحملها مصمّم الشاشة
    //     وبصيغة Convert.ToInt32 — المصمّم = التشغيل.
    //   • المواضع والأحجام والخطوط والنصوص منقولة حرفياً من مصمّم الشاشة (T2) وترتيب التبويب الفعلي لـT2
    //     بعد _ApplyFieldsLayout (RULE-N191): btnPickInvoice 1 … cmbThirdParty 10.
    //   • صفّ «الطرف الثالث» المستقل أسفل الصندوق (SupplierPaymentThirdPartyComboLocation = 230,306)
    //     وارتفاع gbDocument = 344 (SupplierPaymentGbDocumentHeight) كما في الشل (§2.4/§5.4).
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gbDocument = new GroupBox();
        lblParty = new Label();
        lblPartyReq = new Label();
        tlpPartyPicker = new TableLayoutPanel();
        txtPartyId = new TextBox();
        txtSelectedParty = new TextBox();
        btnPickParty = new Button();
        cmbThirdParty = new ComboBox();
        lblInvoice = new Label();
        txtSelectedInvoice = new TextBox();
        btnPickInvoice = new Button();
        btnClearInvoice = new Button();
        lblInvoiceDetails = new Label();
        lblAmount = new Label();
        lblAmountReq = new Label();
        numAmount = new NumericUpDown();
        lblAmountValue = new Label();
        lblCashBox = new Label();
        lblCashBoxReq = new Label();
        cmbCashBox = new ComboBox();
        chkDefaultCashBox = new CheckBox();
        lblPaymentMethod = new Label();
        cmbPaymentMethod = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblDocumentNo = new Label();
        txtDocumentNo = new TextBox();
        lblNotes = new Label();
        lblNotesReq = new Label();
        txtNotes = new TextBox();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        liveTip = new ToolTip(components);
        gbDocument.SuspendLayout();
        tlpPartyPicker.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // gbDocument
        // 
        gbDocument.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbDocument.Controls.Add(lblParty);
        gbDocument.Controls.Add(lblPartyReq);
        gbDocument.Controls.Add(tlpPartyPicker);
        gbDocument.Controls.Add(cmbThirdParty);
        gbDocument.Controls.Add(lblInvoice);
        gbDocument.Controls.Add(txtSelectedInvoice);
        gbDocument.Controls.Add(btnPickInvoice);
        gbDocument.Controls.Add(btnClearInvoice);
        gbDocument.Controls.Add(lblInvoiceDetails);
        gbDocument.Controls.Add(lblAmount);
        gbDocument.Controls.Add(lblAmountReq);
        gbDocument.Controls.Add(numAmount);
        gbDocument.Controls.Add(lblAmountValue);
        gbDocument.Controls.Add(lblCashBox);
        gbDocument.Controls.Add(lblCashBoxReq);
        gbDocument.Controls.Add(cmbCashBox);
        gbDocument.Controls.Add(chkDefaultCashBox);
        gbDocument.Controls.Add(lblPaymentMethod);
        gbDocument.Controls.Add(cmbPaymentMethod);
        gbDocument.Controls.Add(lblDate);
        gbDocument.Controls.Add(dtpDate);
        gbDocument.Controls.Add(lblDocumentNo);
        gbDocument.Controls.Add(txtDocumentNo);
        gbDocument.Controls.Add(lblNotes);
        gbDocument.Controls.Add(lblNotesReq);
        gbDocument.Controls.Add(txtNotes);
        gbDocument.Dock = DockStyle.Fill;
        gbDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbDocument.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbDocument.Location = new Point(0, 0);
        gbDocument.Name = "gbDocument";
        gbDocument.Size = new Size(1483, 344);
        gbDocument.TabIndex = 0;
        gbDocument.TabStop = false;
        gbDocument.Text = "بيانات سند الصرف";
        // 
        // lblParty
        // 
        lblParty.AutoSize = true;
        lblParty.Location = new Point(1368, 24);
        lblParty.Name = "lblParty";
        lblParty.Size = new Size(79, 24);
        lblParty.TabIndex = 13;
        lblParty.Text = "المورد:";
        // 
        // lblPartyReq
        // 
        lblPartyReq.AutoSize = true;
        lblPartyReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPartyReq.ForeColor = System.Drawing.Color.Red;
        lblPartyReq.Location = new Point(1343, 24);
        lblPartyReq.Name = "lblPartyReq";
        lblPartyReq.Size = new Size(23, 24);
        lblPartyReq.TabIndex = 14;
        lblPartyReq.Text = "*";
        // 
        // tlpPartyPicker
        // 
        tlpPartyPicker.ColumnCount = 3;
        tlpPartyPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        tlpPartyPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPartyPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
        tlpPartyPicker.Controls.Add(txtPartyId, 0, 0);
        tlpPartyPicker.Controls.Add(txtSelectedParty, 1, 0);
        tlpPartyPicker.Controls.Add(btnPickParty, 2, 0);
        tlpPartyPicker.Location = new Point(760, 50);
        tlpPartyPicker.Margin = new Padding(0);
        tlpPartyPicker.Name = "tlpPartyPicker";
        tlpPartyPicker.RightToLeft = RightToLeft.Yes;
        tlpPartyPicker.RowCount = 1;
        tlpPartyPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpPartyPicker.Size = new Size(682, 32);
        tlpPartyPicker.TabIndex = 0;
        // 
        // txtPartyId
        // 
        txtPartyId.BackColor = System.Drawing.SystemColors.Control;
        txtPartyId.BorderStyle = BorderStyle.FixedSingle;
        txtPartyId.Dock = DockStyle.Fill;
        txtPartyId.Enabled = false;
        txtPartyId.Font = new Font("Tahoma", 10F);
        txtPartyId.Location = new Point(622, 0);
        txtPartyId.Margin = new Padding(0);
        txtPartyId.Name = "txtPartyId";
        txtPartyId.ReadOnly = true;
        txtPartyId.Size = new Size(60, 32);
        txtPartyId.TabIndex = 2;
        txtPartyId.TabStop = false;
        txtPartyId.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtPartyId, "رقم الطرف في قاعدة البيانات");
        // 
        // txtSelectedParty
        // 
        txtSelectedParty.BackColor = System.Drawing.Color.White;
        txtSelectedParty.BorderStyle = BorderStyle.FixedSingle;
        txtSelectedParty.Dock = DockStyle.Fill;
        txtSelectedParty.Font = new Font("Tahoma", 10F);
        txtSelectedParty.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtSelectedParty.Location = new Point(144, 0);
        txtSelectedParty.Margin = new Padding(0);
        txtSelectedParty.Name = "txtSelectedParty";
        txtSelectedParty.PlaceholderText = "— اختر مورداً —";
        txtSelectedParty.ReadOnly = true;
        txtSelectedParty.Size = new Size(478, 32);
        txtSelectedParty.TabIndex = 1;
        txtSelectedParty.TabStop = false;
        txtSelectedParty.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtSelectedParty, "الطرف المختار للمستند");
        // 
        // btnPickParty
        // 
        btnPickParty.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickParty.Cursor = Cursors.Hand;
        btnPickParty.Dock = DockStyle.Fill;
        btnPickParty.FlatAppearance.BorderSize = 0;
        btnPickParty.FlatStyle = FlatStyle.Flat;
        btnPickParty.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnPickParty.ForeColor = System.Drawing.Color.White;
        btnPickParty.Location = new Point(0, 0);
        btnPickParty.Margin = new Padding(0);
        btnPickParty.Name = "btnPickParty";
        btnPickParty.Size = new Size(144, 32);
        btnPickParty.TabIndex = 0;
        btnPickParty.Text = "✅ اختيار مورد";
        toolTip.SetToolTip(btnPickParty, "اختيار الطرف من قائمته بالبحث");
        btnPickParty.UseVisualStyleBackColor = false;
        btnPickParty.Click += btnPickParty_Click;
        // 
        // cmbThirdParty
        // 
        cmbThirdParty.BackColor = System.Drawing.Color.White;
        cmbThirdParty.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbThirdParty.FlatStyle = FlatStyle.Flat;
        cmbThirdParty.Font = new Font("Tahoma", 10F);
        cmbThirdParty.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cmbThirdParty.Location = new Point(230, 306);
        cmbThirdParty.Name = "cmbThirdParty";
        cmbThirdParty.Size = new Size(310, 32);
        cmbThirdParty.TabIndex = 10;
        toolTip.SetToolTip(cmbThirdParty, "طرف ثالث مرتبط بالمستند (عملاء وموردون) — اختياري");
        cmbThirdParty.SelectedIndexChanged += cmbThirdParty_SelectedIndexChanged;
        // 
        // lblInvoice
        // 
        lblInvoice.AutoSize = true;
        lblInvoice.Location = new Point(563, 24);
        lblInvoice.Name = "lblInvoice";
        lblInvoice.Size = new Size(173, 24);
        lblInvoice.TabIndex = 17;
        lblInvoice.Text = "الفاتورة المرتبطة:";
        // 
        // txtSelectedInvoice
        // 
        txtSelectedInvoice.BackColor = System.Drawing.Color.White;
        txtSelectedInvoice.BorderStyle = BorderStyle.FixedSingle;
        txtSelectedInvoice.Font = new Font("Tahoma", 9F);
        txtSelectedInvoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtSelectedInvoice.Location = new Point(396, 50);
        txtSelectedInvoice.Name = "txtSelectedInvoice";
        txtSelectedInvoice.ReadOnly = true;
        txtSelectedInvoice.Size = new Size(340, 29);
        txtSelectedInvoice.TabIndex = 10;
        txtSelectedInvoice.TabStop = false;
        txtSelectedInvoice.TextAlign = HorizontalAlignment.Right;
        toolTip.SetToolTip(txtSelectedInvoice, "الفاتورة المرتبطة بالسداد (اختياري)");
        // 
        // btnPickInvoice
        // 
        btnPickInvoice.AutoSize = true;
        btnPickInvoice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickInvoice.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickInvoice.Cursor = Cursors.Hand;
        btnPickInvoice.Enabled = false;
        btnPickInvoice.FlatAppearance.BorderSize = 0;
        btnPickInvoice.FlatStyle = FlatStyle.Flat;
        btnPickInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickInvoice.ForeColor = System.Drawing.Color.White;
        btnPickInvoice.Location = new Point(204, 50);
        btnPickInvoice.MaximumSize = new Size(0, 35);
        btnPickInvoice.MinimumSize = new Size(0, 35);
        btnPickInvoice.Name = "btnPickInvoice";
        btnPickInvoice.Padding = new Padding(12, 0, 12, 0);
        btnPickInvoice.Size = new Size(186, 35);
        btnPickInvoice.TabIndex = 1;
        btnPickInvoice.Text = "📄 اختيار فاتورة";
        toolTip.SetToolTip(btnPickInvoice, "اختيار الفاتورة المرتبطة (يلزم اختيار الطرف أولاً)");
        btnPickInvoice.UseVisualStyleBackColor = false;
        btnPickInvoice.Click += btnPickInvoice_Click;
        // 
        // btnClearInvoice
        // 
        btnClearInvoice.AutoSize = true;
        btnClearInvoice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClearInvoice.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClearInvoice.Cursor = Cursors.Hand;
        btnClearInvoice.Enabled = false;
        btnClearInvoice.FlatAppearance.BorderSize = 0;
        btnClearInvoice.FlatStyle = FlatStyle.Flat;
        btnClearInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClearInvoice.ForeColor = System.Drawing.Color.White;
        btnClearInvoice.Location = new Point(36, 50);
        btnClearInvoice.MaximumSize = new Size(0, 35);
        btnClearInvoice.MinimumSize = new Size(0, 35);
        btnClearInvoice.Name = "btnClearInvoice";
        btnClearInvoice.Padding = new Padding(12, 0, 12, 0);
        btnClearInvoice.Size = new Size(137, 35);
        btnClearInvoice.TabIndex = 2;
        btnClearInvoice.Text = "إلغاء الربط";
        toolTip.SetToolTip(btnClearInvoice, "إلغاء ربط الفاتورة مع بقاء المبلغ كما هو");
        btnClearInvoice.UseVisualStyleBackColor = false;
        btnClearInvoice.Click += btnClearInvoice_Click;
        // 
        // lblInvoiceDetails
        // 
        lblInvoiceDetails.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
        lblInvoiceDetails.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblInvoiceDetails.Location = new Point(54, 89);
        lblInvoiceDetails.Name = "lblInvoiceDetails";
        lblInvoiceDetails.Size = new Size(832, 18);
        lblInvoiceDetails.TabIndex = 11;
        lblInvoiceDetails.Text = "—";
        lblInvoiceDetails.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(1369, 108);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(73, 24);
        lblAmount.TabIndex = 15;
        lblAmount.Text = "المبلغ:";
        // 
        // lblAmountReq
        // 
        lblAmountReq.AutoSize = true;
        lblAmountReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblAmountReq.ForeColor = System.Drawing.Color.Red;
        lblAmountReq.Location = new Point(1344, 108);
        lblAmountReq.Name = "lblAmountReq";
        lblAmountReq.Size = new Size(23, 24);
        lblAmountReq.TabIndex = 16;
        lblAmountReq.Text = "*";
        // 
        // numAmount
        // 
        numAmount.BackColor = System.Drawing.Color.White;
        numAmount.DecimalPlaces = 2;
        numAmount.Location = new Point(1052, 134);
        numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.RightToLeft = RightToLeft.Yes;
        numAmount.Size = new Size(390, 32);
        numAmount.TabIndex = 3;
        numAmount.TextAlign = HorizontalAlignment.Center;
        numAmount.ThousandsSeparator = true;
        toolTip.SetToolTip(numAmount, "المبلغ — يظهر تفقيطه بالحروف تلقائياً (إلزامي)");
        numAmount.ValueChanged += numAmount_ValueChanged;
        // 
        // lblAmountValue
        // 
        lblAmountValue.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblAmountValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblAmountValue.Location = new Point(760, 134);
        lblAmountValue.Name = "lblAmountValue";
        lblAmountValue.Size = new Size(284, 32);
        lblAmountValue.TabIndex = 12;
        lblAmountValue.Text = "0.00";
        lblAmountValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblCashBox
        // 
        lblCashBox.AutoSize = true;
        lblCashBox.Location = new Point(635, 108);
        lblCashBox.Name = "lblCashBox";
        lblCashBox.Size = new Size(101, 24);
        lblCashBox.TabIndex = 18;
        lblCashBox.Text = "الصندوق:";
        // 
        // lblCashBoxReq
        // 
        lblCashBoxReq.AutoSize = true;
        lblCashBoxReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCashBoxReq.ForeColor = System.Drawing.Color.Red;
        lblCashBoxReq.Location = new Point(610, 108);
        lblCashBoxReq.Name = "lblCashBoxReq";
        lblCashBoxReq.Size = new Size(23, 24);
        lblCashBoxReq.TabIndex = 19;
        lblCashBoxReq.Text = "*";
        // 
        // cmbCashBox
        // 
        cmbCashBox.BackColor = System.Drawing.Color.White;
        cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCashBox.FlatStyle = FlatStyle.Flat;
        cmbCashBox.Location = new Point(186, 134);
        cmbCashBox.Name = "cmbCashBox";
        cmbCashBox.Size = new Size(550, 32);
        cmbCashBox.TabIndex = 4;
        toolTip.SetToolTip(cmbCashBox, "الصندوق الذي يُخصم منه/إليه المبلغ (إلزامي)");
        cmbCashBox.SelectedIndexChanged += cmbCashBox_SelectedIndexChanged;
        // 
        // chkDefaultCashBox
        // 
        chkDefaultCashBox.AutoSize = true;
        chkDefaultCashBox.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        chkDefaultCashBox.Cursor = Cursors.Hand;
        chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultCashBox.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        chkDefaultCashBox.Location = new Point(68, 137);
        chkDefaultCashBox.Name = "chkDefaultCashBox";
        chkDefaultCashBox.Size = new Size(112, 26);
        chkDefaultCashBox.TabIndex = 5;
        chkDefaultCashBox.Text = "افتراضي";
        toolTip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultCashBox.UseVisualStyleBackColor = false;
        chkDefaultCashBox.CheckedChanged += chkDefaultCashBox_CheckedChanged;
        // 
        // lblPaymentMethod
        // 
        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(1312, 174);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(130, 24);
        lblPaymentMethod.TabIndex = 20;
        lblPaymentMethod.Text = "طريقة الدفع:";
        // 
        // cmbPaymentMethod
        // 
        cmbPaymentMethod.BackColor = System.Drawing.Color.White;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FlatStyle = FlatStyle.Flat;
        cmbPaymentMethod.Font = new Font("Tahoma", 9F);
        cmbPaymentMethod.Location = new Point(990, 200);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(452, 30);
        cmbPaymentMethod.TabIndex = 6;
        toolTip.SetToolTip(cmbPaymentMethod, "طريقة الدفع (وصفية)");
        cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(897, 174);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(77, 24);
        lblDate.TabIndex = 21;
        lblDate.Text = "التاريخ:";
        // 
        // dtpDate
        // 
        dtpDate.BackColor = System.Drawing.Color.White;
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(522, 200);
        dtpDate.Name = "dtpDate";
        dtpDate.RightToLeft = RightToLeft.Yes;
        dtpDate.Size = new Size(452, 32);
        dtpDate.TabIndex = 7;
        toolTip.SetToolTip(dtpDate, "تاريخ المستند");
        dtpDate.ValueChanged += dtpDate_ValueChanged;
        // 
        // lblDocumentNo
        // 
        lblDocumentNo.AutoSize = true;
        lblDocumentNo.Location = new Point(392, 174);
        lblDocumentNo.Name = "lblDocumentNo";
        lblDocumentNo.Size = new Size(114, 24);
        lblDocumentNo.TabIndex = 22;
        lblDocumentNo.Text = "رقم السند:";
        // 
        // txtDocumentNo
        // 
        txtDocumentNo.BackColor = System.Drawing.Color.White;
        txtDocumentNo.Location = new Point(54, 200);
        txtDocumentNo.Name = "txtDocumentNo";
        txtDocumentNo.ReadOnly = true;
        txtDocumentNo.Size = new Size(452, 32);
        txtDocumentNo.TabIndex = 8;
        txtDocumentNo.TabStop = false;
        toolTip.SetToolTip(txtDocumentNo, "رقم السند — إلزامي، قابل للتعديل في وضع الإضافة فقط");
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Location = new Point(1340, 235);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(69, 24);
        lblNotes.TabIndex = 23;
        lblNotes.Text = "البيان:";
        // 
        // lblNotesReq
        // 
        lblNotesReq.AutoSize = true;
        lblNotesReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblNotesReq.ForeColor = System.Drawing.Color.Red;
        lblNotesReq.Location = new Point(1272, 174);
        lblNotesReq.Name = "lblNotesReq";
        lblNotesReq.Size = new Size(23, 24);
        lblNotesReq.TabIndex = 24;
        lblNotesReq.Text = "*";
        lblNotesReq.Visible = false;
        // 
        // txtNotes
        // 
        txtNotes.BackColor = System.Drawing.Color.White;
        txtNotes.Location = new Point(54, 261);
        txtNotes.MaxLength = 500;
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.Size = new Size(1388, 38);
        txtNotes.TabIndex = 9;
        toolTip.SetToolTip(txtNotes, "بيان المستند (اختياري)");
        txtNotes.TextChanged += txtNotes_TextChanged;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // ctrlSupplierPaymentEditor
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        Controls.Add(gbDocument);
        Font = new Font("Tahoma", 10F);
        Name = "ctrlSupplierPaymentEditor";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(1483, 344);
        gbDocument.ResumeLayout(false);
        gbDocument.PerformLayout();
        tlpPartyPicker.ResumeLayout(false);
        tlpPartyPicker.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.GroupBox gbDocument;
    private System.Windows.Forms.Label lblParty;
    private System.Windows.Forms.Label lblPartyReq;
    private System.Windows.Forms.TableLayoutPanel tlpPartyPicker;
    private System.Windows.Forms.TextBox txtPartyId;
    private System.Windows.Forms.TextBox txtSelectedParty;
    private System.Windows.Forms.Button btnPickParty;
    private System.Windows.Forms.ComboBox cmbThirdParty;
    private System.Windows.Forms.Label lblInvoice;
    private System.Windows.Forms.TextBox txtSelectedInvoice;
    private System.Windows.Forms.Button btnPickInvoice;
    private System.Windows.Forms.Button btnClearInvoice;
    private System.Windows.Forms.Label lblInvoiceDetails;
    private System.Windows.Forms.Label lblAmount;
    private System.Windows.Forms.Label lblAmountReq;
    private System.Windows.Forms.NumericUpDown numAmount;
    private System.Windows.Forms.Label lblAmountValue;
    private System.Windows.Forms.Label lblCashBox;
    private System.Windows.Forms.Label lblCashBoxReq;
    private System.Windows.Forms.ComboBox cmbCashBox;
    private System.Windows.Forms.CheckBox chkDefaultCashBox;
    private System.Windows.Forms.Label lblPaymentMethod;
    private System.Windows.Forms.ComboBox cmbPaymentMethod;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblDocumentNo;
    private System.Windows.Forms.TextBox txtDocumentNo;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.Label lblNotesReq;
    private System.Windows.Forms.TextBox txtNotes;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.ToolTip liveTip;
}
