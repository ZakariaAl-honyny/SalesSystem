namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

partial class ctrlExpenseEditor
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
    //   • TASK-089 (Pilot T5) — عنصر محرّر المصروف (صندوق + صرف) المنقول من frmCashDocumentsMaster.
    //   • RULE-N145: كل حقول T5 الدائمة مُعلنة هنا (لا بناء وقت التشغيل) — ولا حقول طرف/طريقة دفع/رقم سند.
    //   • RULE-N134/RULE-N140/RULE-N204: كل لون بالقيمة الحرفية نفسها التي يحملها مصمّم الشاشة
    //     وبصيغة Convert.ToInt32 — المصمّم = التشغيل.
    //   • المواضع والأحجام منقولة حرفياً من تصميم T5 القائم (التاريخ ← الصندوق ← «افتراضي» ← المبلغ ← البيان).
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gbDocument = new GroupBox();
        lblExpenseNo = new Label();
        txtExpenseNo = new TextBox();
        cmbThirdParty = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblCashBox = new Label();
        lblCashBoxReq = new Label();
        cmbCashBox = new ComboBox();
        chkDefaultCashBox = new CheckBox();
        lblAmount = new Label();
        lblAmountReq = new Label();
        numAmount = new NumericUpDown();
        lblNetTotal = new Label();
        lblNetTotalValue = new Label();
        lblExpenseStatus = new Label();
        lblStatusValue = new Label();
        lblNotes = new Label();
        lblNotesReq = new Label();
        txtNotes = new TextBox();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        liveTip = new ToolTip(components);
        gbDocument.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // gbDocument
        // 
        gbDocument.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbDocument.Controls.Add(lblExpenseNo);
        gbDocument.Controls.Add(txtExpenseNo);
        gbDocument.Controls.Add(cmbThirdParty);
        gbDocument.Controls.Add(lblDate);
        gbDocument.Controls.Add(dtpDate);
        gbDocument.Controls.Add(lblCashBox);
        gbDocument.Controls.Add(lblCashBoxReq);
        gbDocument.Controls.Add(cmbCashBox);
        gbDocument.Controls.Add(chkDefaultCashBox);
        gbDocument.Controls.Add(lblAmount);
        gbDocument.Controls.Add(lblAmountReq);
        gbDocument.Controls.Add(numAmount);
        gbDocument.Controls.Add(lblNetTotal);
        gbDocument.Controls.Add(lblNetTotalValue);
        gbDocument.Controls.Add(lblExpenseStatus);
        gbDocument.Controls.Add(lblStatusValue);
        gbDocument.Controls.Add(lblNotes);
        gbDocument.Controls.Add(lblNotesReq);
        gbDocument.Controls.Add(txtNotes);
        gbDocument.Dock = DockStyle.Fill;
        gbDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbDocument.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbDocument.Location = new Point(0, 0);
        gbDocument.Name = "gbDocument";
        gbDocument.Size = new Size(1483, 304);
        gbDocument.TabIndex = 0;
        gbDocument.TabStop = false;
        gbDocument.Text = "بيانات المصروف";
        // 
        // lblExpenseNo
        // 
        lblExpenseNo.AutoSize = true;
        lblExpenseNo.Location = new Point(1310, 24);
        lblExpenseNo.Name = "lblExpenseNo";
        lblExpenseNo.Size = new Size(145, 24);
        lblExpenseNo.TabIndex = 25;
        lblExpenseNo.Text = "رقم المصروف:";
        // 
        // txtExpenseNo
        // 
        txtExpenseNo.BackColor = System.Drawing.Color.White;
        txtExpenseNo.Location = new Point(1130, 50);
        txtExpenseNo.Name = "txtExpenseNo";
        txtExpenseNo.ReadOnly = true;
        txtExpenseNo.Size = new Size(300, 32);
        txtExpenseNo.TabIndex = 26;
        txtExpenseNo.TabStop = false;
        toolTip.SetToolTip(txtExpenseNo, "رقم المصروف — إلزامي، قابل للتعديل في وضع الإضافة فقط");
        // 
        // cmbThirdParty
        // 
        cmbThirdParty.BackColor = System.Drawing.Color.White;
        cmbThirdParty.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbThirdParty.FlatStyle = FlatStyle.Flat;
        cmbThirdParty.Font = new Font("Tahoma", 10F);
        cmbThirdParty.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cmbThirdParty.Location = new Point(10, 54);
        cmbThirdParty.Name = "cmbThirdParty";
        cmbThirdParty.Size = new Size(220, 32);
        cmbThirdParty.TabIndex = 1;
        toolTip.SetToolTip(cmbThirdParty, "طرف ثالث مرتبط بالمستند (عملاء وموردون) — اختياري");
        cmbThirdParty.SelectedIndexChanged += cmbThirdParty_SelectedIndexChanged;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(985, 24);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(77, 24);
        lblDate.TabIndex = 21;
        lblDate.Text = "التاريخ:";
        // 
        // dtpDate
        // 
        dtpDate.BackColor = System.Drawing.Color.White;
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(760, 50);
        dtpDate.Name = "dtpDate";
        dtpDate.RightToLeft = RightToLeft.Yes;
        dtpDate.Size = new Size(300, 32);
        dtpDate.TabIndex = 2;
        toolTip.SetToolTip(dtpDate, "تاريخ المستند");
        dtpDate.ValueChanged += dtpDate_ValueChanged;
        // 
        // lblCashBox
        // 
        lblCashBox.AutoSize = true;
        lblCashBox.Location = new Point(499, 24);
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
        lblCashBoxReq.Location = new Point(477, 24);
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
        cmbCashBox.Location = new Point(360, 50);
        cmbCashBox.Name = "cmbCashBox";
        cmbCashBox.Size = new Size(240, 32);
        cmbCashBox.TabIndex = 3;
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
        chkDefaultCashBox.Location = new Point(240, 53);
        chkDefaultCashBox.Name = "chkDefaultCashBox";
        chkDefaultCashBox.Size = new Size(112, 26);
        chkDefaultCashBox.TabIndex = 4;
        chkDefaultCashBox.Text = "افتراضي";
        toolTip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultCashBox.UseVisualStyleBackColor = false;
        chkDefaultCashBox.CheckedChanged += chkDefaultCashBox_CheckedChanged;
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
        numAmount.TabIndex = 5;
        numAmount.TextAlign = HorizontalAlignment.Center;
        numAmount.ThousandsSeparator = true;
        toolTip.SetToolTip(numAmount, "المبلغ — يظهر تفقيطه بالحروف تلقائياً (إلزامي)");
        numAmount.ValueChanged += numAmount_ValueChanged;
        // 
        // lblNetTotal
        // 
        lblNetTotal.AutoSize = true;
        lblNetTotal.Location = new Point(944, 108);
        lblNetTotal.Name = "lblNetTotal";
        lblNetTotal.Size = new Size(139, 24);
        lblNetTotal.TabIndex = 27;
        lblNetTotal.Text = "صافي المبلغ:";
        // 
        // lblNetTotalValue
        // 
        lblNetTotalValue.BackColor = System.Drawing.Color.White;
        lblNetTotalValue.BorderStyle = BorderStyle.FixedSingle;
        lblNetTotalValue.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        lblNetTotalValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblNetTotalValue.Location = new Point(760, 134);
        lblNetTotalValue.Name = "lblNetTotalValue";
        lblNetTotalValue.Size = new Size(284, 32);
        lblNetTotalValue.TabIndex = 28;
        lblNetTotalValue.Text = "0.00";
        lblNetTotalValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblExpenseStatus
        // 
        lblExpenseStatus.AutoSize = true;
        lblExpenseStatus.Location = new Point(540, 108);
        lblExpenseStatus.Name = "lblExpenseStatus";
        lblExpenseStatus.Size = new Size(72, 24);
        lblExpenseStatus.TabIndex = 29;
        lblExpenseStatus.Text = "الحالة:";
        // 
        // lblStatusValue
        // 
        lblStatusValue.BackColor = System.Drawing.Color.White;
        lblStatusValue.BorderStyle = BorderStyle.FixedSingle;
        lblStatusValue.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblStatusValue.Location = new Point(350, 134);
        lblStatusValue.Name = "lblStatusValue";
        lblStatusValue.Size = new Size(270, 32);
        lblStatusValue.TabIndex = 30;
        lblStatusValue.Text = "—";
        lblStatusValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Location = new Point(1300, 174);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(151, 24);
        lblNotes.TabIndex = 23;
        lblNotes.Text = "البيان / ملاحظات:";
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
        // 
        // txtNotes
        // 
        txtNotes.BackColor = System.Drawing.Color.White;
        txtNotes.Location = new Point(54, 200);
        txtNotes.MaxLength = 500;
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.Size = new Size(1388, 60);
        txtNotes.TabIndex = 6;
        toolTip.SetToolTip(txtNotes, "بيان المصروف (إلزامي)");
        txtNotes.TextChanged += txtNotes_TextChanged;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // ctrlExpenseEditor
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        Controls.Add(gbDocument);
        Font = new Font("Tahoma", 10F);
        Name = "ctrlExpenseEditor";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(1483, 304);
        gbDocument.ResumeLayout(false);
        gbDocument.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.GroupBox gbDocument;
    private System.Windows.Forms.Label lblExpenseNo;
    private System.Windows.Forms.TextBox txtExpenseNo;
    private System.Windows.Forms.ComboBox cmbThirdParty;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblCashBox;
    private System.Windows.Forms.Label lblCashBoxReq;
    private System.Windows.Forms.ComboBox cmbCashBox;
    private System.Windows.Forms.CheckBox chkDefaultCashBox;
    private System.Windows.Forms.Label lblAmount;
    private System.Windows.Forms.Label lblAmountReq;
    private System.Windows.Forms.NumericUpDown numAmount;
    private System.Windows.Forms.Label lblNetTotal;
    private System.Windows.Forms.Label lblNetTotalValue;
    private System.Windows.Forms.Label lblExpenseStatus;
    private System.Windows.Forms.Label lblStatusValue;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.Label lblNotesReq;
    private System.Windows.Forms.TextBox txtNotes;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.ToolTip liveTip;
}
