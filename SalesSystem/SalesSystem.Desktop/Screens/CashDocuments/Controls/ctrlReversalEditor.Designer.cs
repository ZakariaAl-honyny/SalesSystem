namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

partial class ctrlReversalEditor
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
    //   • TASK-089 (المرحلة 2-ج — T3/T4) — عنصر محرّر عكس السند (T3: عميل+صرف = عكس سند قبض · T4: مورد+قبض = عكس سند صرف)
    //     المنقول من frmCashDocumentsMaster.
    //   • RULE-N145: كل حقول T3/T4 الدائمة مُعلنة هنا (لا بناء وقت التشغيل) — ولا حقول مصروف/ربط بفاتورة.
    //   • RULE-N134/RULE-N140/RULE-N204: كل لون بالقيمة الحرفية نفسها التي يحملها مصمّم الشاشة
    //     وبصيغة Convert.ToInt32 — المصمّم = التشغيل (القيم الافتراضية = T3؛ وConfigure(kind) يبدّل نصوص T4).
    //   • المواضع والأحجام والخطوط والنصوص منقولة حرفياً من مصمّم الشاشة (gbDocument 304 + gbOriginalDocument 150
    //     عند y=309 داخل 1483x462 — ارتفاع pnlFields 468 في T3/T4) وترتيب التبويب الفعلي بعد _ApplyFieldsLayout.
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
        gbOriginalDocument = new GroupBox();
        lblOriginalDoc = new Label();
        btnPickOriginal = new Button();
        txtOriginalNo = new TextBox();
        lblOriginalIdCaption = new Label();
        txtOriginalId = new TextBox();
        lblOriginalSummary = new Label();
        lblOriginalCount = new Label();
        lblRevInvoice = new Label();
        lblRevInvoiceReq = new Label();
        txtRevInvoice = new TextBox();
        txtRevInvoiceId = new TextBox();
        btnPickRevInvoice = new Button();
        lblRevInvoiceCap = new Label();
        cmsOriginal = new ContextMenuStrip(components);
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        liveTip = new ToolTip(components);
        gbDocument.SuspendLayout();
        tlpPartyPicker.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        gbOriginalDocument.SuspendLayout();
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
        gbDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbDocument.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbDocument.Location = new Point(0, 0);
        gbDocument.Name = "gbDocument";
        gbDocument.Size = new Size(1483, 304);
        gbDocument.TabIndex = 0;
        gbDocument.TabStop = false;
        gbDocument.Text = "بيانات عكس سند القبض";
        // 
        // lblParty
        // 
        lblParty.AutoSize = true;
        lblParty.Location = new Point(1368, 24);
        lblParty.Name = "lblParty";
        lblParty.Size = new Size(79, 24);
        lblParty.TabIndex = 13;
        lblParty.Text = "العميل:";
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
        txtSelectedParty.PlaceholderText = "— اختر عميلاً —";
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
        btnPickParty.Text = "✅ اختيار عميل";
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
        cmbThirdParty.Location = new Point(244, 12);
        cmbThirdParty.Name = "cmbThirdParty";
        cmbThirdParty.Size = new Size(310, 32);
        cmbThirdParty.TabIndex = 2;
        toolTip.SetToolTip(cmbThirdParty, "طرف ثالث مرتبط بالمستند (عملاء وموردون) — اختياري");
        cmbThirdParty.SelectedIndexChanged += cmbThirdParty_SelectedIndexChanged;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(1369, 108);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(102, 24);
        lblAmount.TabIndex = 15;
        lblAmount.Text = "مبلغ العكس:";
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
        numAmount.TabIndex = 5;
        numAmount.TextAlign = HorizontalAlignment.Center;
        numAmount.ThousandsSeparator = true;
        toolTip.SetToolTip(numAmount, "مبلغ العكس — يظهر تفقيطه بالحروف تلقائياً (إلزامي)");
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
        cmbCashBox.TabIndex = 6;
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
        chkDefaultCashBox.TabIndex = 7;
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
        cmbPaymentMethod.TabIndex = 8;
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
        dtpDate.TabIndex = 9;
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
        txtDocumentNo.TabIndex = 10;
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
        txtNotes.TabIndex = 11;
        toolTip.SetToolTip(txtNotes, "بيان المستند (اختياري)");
        txtNotes.TextChanged += txtNotes_TextChanged;
        // 
        // gbOriginalDocument
        // 
        gbOriginalDocument.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbOriginalDocument.Controls.Add(lblOriginalDoc);
        gbOriginalDocument.Controls.Add(btnPickOriginal);
        gbOriginalDocument.Controls.Add(txtOriginalNo);
        gbOriginalDocument.Controls.Add(lblOriginalIdCaption);
        gbOriginalDocument.Controls.Add(txtOriginalId);
        gbOriginalDocument.Controls.Add(lblOriginalSummary);
        gbOriginalDocument.Controls.Add(lblOriginalCount);
        gbOriginalDocument.Controls.Add(lblRevInvoice);
        gbOriginalDocument.Controls.Add(lblRevInvoiceReq);
        gbOriginalDocument.Controls.Add(txtRevInvoice);
        gbOriginalDocument.Controls.Add(txtRevInvoiceId);
        gbOriginalDocument.Controls.Add(btnPickRevInvoice);
        gbOriginalDocument.Controls.Add(lblRevInvoiceCap);
        gbOriginalDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbOriginalDocument.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbOriginalDocument.Location = new Point(0, 309);
        gbOriginalDocument.Name = "gbOriginalDocument";
        gbOriginalDocument.Size = new Size(1483, 150);
        gbOriginalDocument.TabIndex = 2;
        gbOriginalDocument.TabStop = false;
        gbOriginalDocument.Text = "المستند الأصلي — المتبقي القابل للعكس";
        // 
        // lblOriginalDoc
        // 
        lblOriginalDoc.AutoSize = true;
        lblOriginalDoc.Location = new Point(1330, 22);
        lblOriginalDoc.Name = "lblOriginalDoc";
        lblOriginalDoc.Size = new Size(170, 24);
        lblOriginalDoc.TabIndex = 0;
        lblOriginalDoc.Text = "المستند الأصلي:";
        // 
        // btnPickOriginal
        // 
        btnPickOriginal.AutoSize = true;
        btnPickOriginal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickOriginal.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickOriginal.Cursor = Cursors.Hand;
        btnPickOriginal.Enabled = false;
        btnPickOriginal.FlatAppearance.BorderSize = 0;
        btnPickOriginal.FlatStyle = FlatStyle.Flat;
        btnPickOriginal.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickOriginal.ForeColor = System.Drawing.Color.White;
        btnPickOriginal.Location = new Point(1100, 20);
        btnPickOriginal.MaximumSize = new Size(0, 35);
        btnPickOriginal.MinimumSize = new Size(0, 35);
        btnPickOriginal.Name = "btnPickOriginal";
        btnPickOriginal.Padding = new Padding(12, 0, 12, 0);
        btnPickOriginal.Size = new Size(283, 35);
        btnPickOriginal.TabIndex = 1;
        btnPickOriginal.Text = "📄 اختيار المستند الأصلي";
        toolTip.SetToolTip(btnPickOriginal, "سندات الطرف المُرحّلة التي لها متبقٍّ قابل للعكس");
        btnPickOriginal.UseVisualStyleBackColor = false;
        btnPickOriginal.Click += btnPickOriginal_Click;
        // 
        // txtOriginalNo
        // 
        txtOriginalNo.BackColor = System.Drawing.Color.White;
        txtOriginalNo.BorderStyle = BorderStyle.FixedSingle;
        txtOriginalNo.Font = new Font("Tahoma", 10F);
        txtOriginalNo.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtOriginalNo.Location = new Point(770, 20);
        txtOriginalNo.Name = "txtOriginalNo";
        txtOriginalNo.ReadOnly = true;
        txtOriginalNo.Size = new Size(320, 32);
        txtOriginalNo.TabIndex = 2;
        txtOriginalNo.TabStop = false;
        txtOriginalNo.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtOriginalNo, "رقم السند الأصلي المختار");
        // 
        // lblOriginalIdCaption
        // 
        lblOriginalIdCaption.AutoSize = true;
        lblOriginalIdCaption.Location = new Point(700, 24);
        lblOriginalIdCaption.Name = "lblOriginalIdCaption";
        lblOriginalIdCaption.Size = new Size(85, 24);
        lblOriginalIdCaption.TabIndex = 3;
        lblOriginalIdCaption.Text = "المعرّف:";
        // 
        // txtOriginalId
        // 
        txtOriginalId.BackColor = System.Drawing.SystemColors.Control;
        txtOriginalId.BorderStyle = BorderStyle.FixedSingle;
        txtOriginalId.Enabled = false;
        txtOriginalId.Font = new Font("Tahoma", 10F);
        txtOriginalId.Location = new Point(630, 20);
        txtOriginalId.Name = "txtOriginalId";
        txtOriginalId.ReadOnly = true;
        txtOriginalId.Size = new Size(60, 32);
        txtOriginalId.TabIndex = 4;
        txtOriginalId.TabStop = false;
        txtOriginalId.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtOriginalId, "معرّف المستند الأصلي في قاعدة البيانات");
        // 
        // lblOriginalSummary
        // 
        lblOriginalSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblOriginalSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblOriginalSummary.Location = new Point(700, 62);
        lblOriginalSummary.Name = "lblOriginalSummary";
        lblOriginalSummary.Size = new Size(760, 26);
        lblOriginalSummary.TabIndex = 5;
        lblOriginalSummary.Text = "الأصلي: 0.00 — المُعكَس سابقاً: 0.00 — المتبقي القابل للعكس: 0.00";
        lblOriginalSummary.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblOriginalCount
        // 
        lblOriginalCount.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblOriginalCount.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblOriginalCount.Location = new Point(520, 62);
        lblOriginalCount.Name = "lblOriginalCount";
        lblOriginalCount.Size = new Size(170, 26);
        lblOriginalCount.TabIndex = 6;
        lblOriginalCount.Text = "عدد العكوس: 0";
        lblOriginalCount.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblRevInvoice
        // 
        lblRevInvoice.AutoSize = true;
        lblRevInvoice.Location = new Point(1290, 102);
        lblRevInvoice.Name = "lblRevInvoice";
        lblRevInvoice.Size = new Size(175, 24);
        lblRevInvoice.TabIndex = 7;
        lblRevInvoice.Text = "الفاتورة (التخصيص):";
        lblRevInvoice.Visible = false;
        // 
        // lblRevInvoiceReq
        // 
        lblRevInvoiceReq.AutoSize = true;
        lblRevInvoiceReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblRevInvoiceReq.ForeColor = System.Drawing.Color.Red;
        lblRevInvoiceReq.Location = new Point(1262, 102);
        lblRevInvoiceReq.Name = "lblRevInvoiceReq";
        lblRevInvoiceReq.Size = new Size(23, 24);
        lblRevInvoiceReq.TabIndex = 8;
        lblRevInvoiceReq.Text = "*";
        lblRevInvoiceReq.Visible = false;
        // 
        // txtRevInvoice
        // 
        txtRevInvoice.BackColor = System.Drawing.Color.White;
        txtRevInvoice.BorderStyle = BorderStyle.FixedSingle;
        txtRevInvoice.Font = new Font("Tahoma", 10F);
        txtRevInvoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtRevInvoice.Location = new Point(400, 98);
        txtRevInvoice.Name = "txtRevInvoice";
        txtRevInvoice.PlaceholderText = "— اختر الفاتورة —";
        txtRevInvoice.ReadOnly = true;
        txtRevInvoice.Size = new Size(600, 32);
        txtRevInvoice.TabIndex = 9;
        txtRevInvoice.TabStop = false;
        txtRevInvoice.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtRevInvoice, "الفاتورة المخصَّص عليها من السند الأصلي — المخصّص والقابل للعكس");
        txtRevInvoice.Visible = false;
        // 
        // txtRevInvoiceId
        // 
        txtRevInvoiceId.BackColor = System.Drawing.SystemColors.Control;
        txtRevInvoiceId.BorderStyle = BorderStyle.FixedSingle;
        txtRevInvoiceId.Enabled = false;
        txtRevInvoiceId.Font = new Font("Tahoma", 10F);
        txtRevInvoiceId.Location = new Point(330, 98);
        txtRevInvoiceId.Name = "txtRevInvoiceId";
        txtRevInvoiceId.ReadOnly = true;
        txtRevInvoiceId.Size = new Size(60, 32);
        txtRevInvoiceId.TabIndex = 10;
        txtRevInvoiceId.TabStop = false;
        txtRevInvoiceId.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtRevInvoiceId, "معرّف الفاتورة المخصَّص عليها في قاعدة البيانات");
        txtRevInvoiceId.Visible = false;
        // 
        // btnPickRevInvoice
        // 
        btnPickRevInvoice.AutoSize = true;
        btnPickRevInvoice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickRevInvoice.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickRevInvoice.Cursor = Cursors.Hand;
        btnPickRevInvoice.Enabled = false;
        btnPickRevInvoice.FlatAppearance.BorderSize = 0;
        btnPickRevInvoice.FlatStyle = FlatStyle.Flat;
        btnPickRevInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickRevInvoice.ForeColor = System.Drawing.Color.White;
        btnPickRevInvoice.Location = new Point(1020, 96);
        btnPickRevInvoice.MaximumSize = new Size(0, 35);
        btnPickRevInvoice.MinimumSize = new Size(0, 35);
        btnPickRevInvoice.Name = "btnPickRevInvoice";
        btnPickRevInvoice.Padding = new Padding(12, 0, 12, 0);
        btnPickRevInvoice.Size = new Size(190, 35);
        btnPickRevInvoice.TabIndex = 11;
        btnPickRevInvoice.Text = "📄 اختيار الفاتورة";
        toolTip.SetToolTip(btnPickRevInvoice, "فواتير السند الأصلي المخصَّص عليها التي لها متبقٍّ قابل للعكس");
        btnPickRevInvoice.UseVisualStyleBackColor = false;
        btnPickRevInvoice.Visible = false;
        btnPickRevInvoice.Click += btnPickRevInvoice_Click;
        // 
        // lblRevInvoiceCap
        // 
        lblRevInvoiceCap.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblRevInvoiceCap.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblRevInvoiceCap.Location = new Point(30, 102);
        lblRevInvoiceCap.Name = "lblRevInvoiceCap";
        lblRevInvoiceCap.Size = new Size(280, 24);
        lblRevInvoiceCap.TabIndex = 12;
        lblRevInvoiceCap.Text = "سقف العكس: 0.00";
        lblRevInvoiceCap.TextAlign = ContentAlignment.MiddleRight;
        lblRevInvoiceCap.Visible = false;
        // 
        // cmsOriginal
        // 
        cmsOriginal.ImageScalingSize = new Size(24, 24);
        cmsOriginal.Name = "cmsOriginal";
        cmsOriginal.Size = new Size(61, 4);
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // ctrlReversalEditor
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        Controls.Add(gbDocument);
        Controls.Add(gbOriginalDocument);
        Font = new Font("Tahoma", 10F);
        Name = "ctrlReversalEditor";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(1483, 462);
        gbDocument.ResumeLayout(false);
        gbDocument.PerformLayout();
        tlpPartyPicker.ResumeLayout(false);
        tlpPartyPicker.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        gbOriginalDocument.ResumeLayout(false);
        gbOriginalDocument.PerformLayout();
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
    private System.Windows.Forms.GroupBox gbOriginalDocument;
    private System.Windows.Forms.Label lblOriginalDoc;
    private System.Windows.Forms.Button btnPickOriginal;
    private System.Windows.Forms.TextBox txtOriginalNo;
    private System.Windows.Forms.Label lblOriginalIdCaption;
    private System.Windows.Forms.TextBox txtOriginalId;
    private System.Windows.Forms.Label lblOriginalSummary;
    private System.Windows.Forms.Label lblOriginalCount;
    private System.Windows.Forms.Label lblRevInvoice;
    private System.Windows.Forms.Label lblRevInvoiceReq;
    private System.Windows.Forms.TextBox txtRevInvoice;
    private System.Windows.Forms.TextBox txtRevInvoiceId;
    private System.Windows.Forms.Button btnPickRevInvoice;
    private System.Windows.Forms.Label lblRevInvoiceCap;
    private System.Windows.Forms.ContextMenuStrip cmsOriginal;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.ToolTip liveTip;
}
