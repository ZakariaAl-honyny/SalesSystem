namespace SalesSystem.Desktop.Screens.Inventory.Forms
{
    partial class frmAddUpdateInventoryAdjustment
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            errorProvider = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            chkDefaultWarehouse = new CheckBox();
            cmbExpiryChoice = new ComboBox();
            liveTip = new ToolTip(components);
            cmsLines = new ContextMenuStrip(components);
            miCopyCell = new ToolStripMenuItem();
            miRefresh = new ToolStripMenuItem();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            btnNew = new Button();
            btnSaveDraft = new Button();
            btnPost = new Button();
            btnClose = new Button();
            groupHeader = new GroupBox();
            lblAdjustmentNo = new Label();
            txtAdjustmentNo = new TextBox();
            lblWarehouseReq = new Label();
            lblWarehouse = new Label();
            cmbWarehouse = new ComboBox();
            lblAdjustmentTypeReq = new Label();
            lblAdjustmentType = new Label();
            flpAdjustmentTypes = new FlowLayoutPanel();
            rbTypeAddition = new RadioButton();
            rbTypeDeduction = new RadioButton();
            rbTypeCorrection = new RadioButton();
            rbTypeOpening = new RadioButton();
            lblAdjustmentTypeHint = new Label();
            lblReasonReq = new Label();
            lblReason = new Label();
            txtReason = new TextBox();
            gbTotals = new GroupBox();
            label1 = new Label();
            lblLinesCount = new Label();
            lblTotalsDiffTitle = new Label();
            lblTotalsDiff = new Label();
            lblTotalsValueTitle = new Label();
            txtTotalsValue = new TextBox();
            gbEntry = new GroupBox();
            pnlLineEntry = new Panel();
            lblEntryProduct = new Label();
            txtEntryProduct = new TextBox();
            lblEntryProductId = new Label();
            txtEntryProductId = new TextBox();
            txtBarcodeEntry = new TextBox();
            lblEntryExpected = new Label();
            txtEntryExpected = new TextBox();
            lblEntryActual = new Label();
            txtEntryActual = new TextBox();
            lblEntryUnitCost = new Label();
            txtEntryUnitCost = new TextBox();
            lblEntryDiffCaption = new Label();
            txtEntryDiff = new TextBox();
            lblExpiryCaption = new Label();
            dtpExpiry = new DateTimePicker();
            lblExpiryChoiceCaption = new Label();
            btnAddLine = new Button();
            lblEntryUnitCaption = new Label();
            cmbEntryUnit = new ComboBox();
            groupLines = new GroupBox();
            dgvLines = new DataGridView();
            lblEmpty = new Label();
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            cmsLines.SuspendLayout();
            gbToolbar.SuspendLayout();
            groupHeader.SuspendLayout();
            flpAdjustmentTypes.SuspendLayout();
            gbTotals.SuspendLayout();
            gbEntry.SuspendLayout();
            pnlLineEntry.SuspendLayout();
            groupLines.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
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
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 300;
            toolTip1.BackColor = Color.White;
            toolTip1.ForeColor = Color.Black;
            // 
            // chkDefaultWarehouse
            // 
            chkDefaultWarehouse.AutoSize = true;
            chkDefaultWarehouse.BackColor = Color.FromArgb(170, 220, 170);
            chkDefaultWarehouse.Cursor = Cursors.Hand;
            chkDefaultWarehouse.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            chkDefaultWarehouse.ForeColor = Color.FromArgb(14, 82, 52);
            chkDefaultWarehouse.Location = new Point(561, 68);
            chkDefaultWarehouse.Name = "chkDefaultWarehouse";
            chkDefaultWarehouse.Size = new Size(112, 26);
            chkDefaultWarehouse.TabIndex = 8;
            chkDefaultWarehouse.Text = "افتراضي";
            toolTip1.SetToolTip(chkDefaultWarehouse, "استخدام المخزن الافتراضي المحفوظ في إعدادات النظام");
            chkDefaultWarehouse.UseVisualStyleBackColor = false;
            // 
            // cmbExpiryChoice
            // 
            cmbExpiryChoice.BackColor = Color.White;
            cmbExpiryChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExpiryChoice.FlatStyle = FlatStyle.Flat;
            cmbExpiryChoice.Font = new Font("Tahoma", 10F);
            cmbExpiryChoice.ForeColor = Color.FromArgb(33, 37, 41);
            cmbExpiryChoice.FormattingEnabled = true;
            cmbExpiryChoice.Items.AddRange(new object[] { "نعم", "لا" });
            cmbExpiryChoice.Location = new Point(361, 34);
            cmbExpiryChoice.Name = "cmbExpiryChoice";
            cmbExpiryChoice.RightToLeft = RightToLeft.Yes;
            cmbExpiryChoice.Size = new Size(120, 32);
            cmbExpiryChoice.TabIndex = 4;
            toolTip1.SetToolTip(cmbExpiryChoice, "اختر «نعم» لتفعيل تاريخ انتهاء الدفعة واختيار التاريخ، أو «لا» إذا لم يكن للسطر تاريخ انتهاء");
            // 
            // lblEntryUnitCaption
            // 
            lblEntryUnitCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryUnitCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryUnitCaption.Location = new Point(961, 8);
            lblEntryUnitCaption.Name = "lblEntryUnitCaption";
            lblEntryUnitCaption.Size = new Size(120, 22);
            lblEntryUnitCaption.TabIndex = 17;
            lblEntryUnitCaption.Text = "الوحدة:";
            lblEntryUnitCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbEntryUnit
            // 
            cmbEntryUnit.BackColor = Color.White;
            cmbEntryUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEntryUnit.FlatStyle = FlatStyle.Flat;
            cmbEntryUnit.Font = new Font("Tahoma", 10F);
            cmbEntryUnit.ForeColor = Color.FromArgb(33, 37, 41);
            cmbEntryUnit.FormattingEnabled = true;
            cmbEntryUnit.Location = new Point(961, 34);
            cmbEntryUnit.Name = "cmbEntryUnit";
            cmbEntryUnit.RightToLeft = RightToLeft.Yes;
            cmbEntryUnit.Size = new Size(120, 32);
            cmbEntryUnit.TabIndex = 16;
            toolTip1.SetToolTip(cmbEntryUnit, "وحدة القياس التي تُدخل بها الكميتان والتكلفة — تغييرها يعيد حساب «الكمية المتوقعة» من الرصيد");
            // 
            // liveTip
            // 
            liveTip.AutomaticDelay = 300;
            liveTip.BackColor = Color.White;
            liveTip.ForeColor = Color.Black;
            // 
            // cmsLines
            // 
            cmsLines.ImageScalingSize = new Size(24, 24);
            cmsLines.Items.AddRange(new ToolStripItem[] { miCopyCell, miRefresh });
            cmsLines.Name = "cmsLines";
            cmsLines.RightToLeft = RightToLeft.Yes;
            cmsLines.Size = new Size(259, 68);
            // 
            // miCopyCell
            // 
            miCopyCell.Name = "miCopyCell";
            miCopyCell.Size = new Size(258, 32);
            miCopyCell.Text = "📋 نسخ قيمة الخلية";
            miCopyCell.Click += miCopyCell_Click;
            // 
            // miRefresh
            // 
            miRefresh.Name = "miRefresh";
            miRefresh.Size = new Size(258, 32);
            miRefresh.Text = "🔄 تحديث البيانات (F5)";
            miRefresh.Click += miRefresh_Click;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Top;
            lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Margin = new Padding(0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1412, 50);
            lblMode.TabIndex = 0;
            lblMode.Text = "تسوية مخزون";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(btnNew);
            gbToolbar.Controls.Add(btnSaveDraft);
            gbToolbar.Controls.Add(btnPost);
            gbToolbar.Controls.Add(btnClose);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 50);
            gbToolbar.Margin = new Padding(0);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(8);
            gbToolbar.Size = new Size(1412, 64);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر التسوية";
            // 
            // btnNew
            // 
            btnNew.AutoSize = true;
            btnNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNew.BackColor = Color.FromArgb(13, 110, 253);
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(1180, 26);
            btnNew.MaximumSize = new Size(0, 35);
            btnNew.MinimumSize = new Size(0, 35);
            btnNew.Name = "btnNew";
            btnNew.Padding = new Padding(12, 0, 12, 0);
            btnNew.Size = new Size(120, 35);
            btnNew.TabIndex = 3;
            btnNew.Text = "🆕 جديد";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnSaveDraft
            // 
            btnSaveDraft.AutoSize = true;
            btnSaveDraft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveDraft.BackColor = Color.FromArgb(25, 135, 84);
            btnSaveDraft.Cursor = Cursors.Hand;
            btnSaveDraft.FlatAppearance.BorderSize = 0;
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnSaveDraft.ForeColor = Color.White;
            btnSaveDraft.Location = new Point(984, 26);
            btnSaveDraft.MaximumSize = new Size(0, 35);
            btnSaveDraft.MinimumSize = new Size(0, 35);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Padding = new Padding(12, 0, 12, 0);
            btnSaveDraft.Size = new Size(190, 35);
            btnSaveDraft.TabIndex = 0;
            btnSaveDraft.Text = "💾 حفظ مسودة";
            btnSaveDraft.UseVisualStyleBackColor = false;
            btnSaveDraft.Click += btnSaveDraft_Click;
            // 
            // btnPost
            // 
            btnPost.AutoSize = true;
            btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPost.BackColor = Color.FromArgb(25, 135, 84);
            btnPost.Cursor = Cursors.Hand;
            btnPost.FlatAppearance.BorderSize = 0;
            btnPost.FlatStyle = FlatStyle.Flat;
            btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(799, 26);
            btnPost.MaximumSize = new Size(0, 35);
            btnPost.MinimumSize = new Size(0, 35);
            btnPost.Name = "btnPost";
            btnPost.Padding = new Padding(12, 0, 12, 0);
            btnPost.Size = new Size(179, 35);
            btnPost.TabIndex = 1;
            btnPost.Text = "📤 ترحيل (F4)";
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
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
            btnClose.Location = new Point(664, 26);
            btnClose.MaximumSize = new Size(0, 35);
            btnClose.MinimumSize = new Size(0, 35);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(129, 35);
            btnClose.TabIndex = 2;
            btnClose.Text = "✖ إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // groupHeader
            // 
            groupHeader.BackColor = Color.FromArgb(170, 220, 170);
            groupHeader.Controls.Add(lblAdjustmentNo);
            groupHeader.Controls.Add(txtAdjustmentNo);
            groupHeader.Controls.Add(lblWarehouseReq);
            groupHeader.Controls.Add(lblWarehouse);
            groupHeader.Controls.Add(cmbWarehouse);
            groupHeader.Controls.Add(chkDefaultWarehouse);
            groupHeader.Controls.Add(lblAdjustmentTypeReq);
            groupHeader.Controls.Add(lblAdjustmentType);
            groupHeader.Controls.Add(flpAdjustmentTypes);
            groupHeader.Controls.Add(lblAdjustmentTypeHint);
            groupHeader.Controls.Add(lblReasonReq);
            groupHeader.Controls.Add(lblReason);
            groupHeader.Controls.Add(txtReason);
            groupHeader.Dock = DockStyle.Top;
            groupHeader.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            groupHeader.ForeColor = Color.FromArgb(33, 37, 41);
            groupHeader.Location = new Point(0, 114);
            groupHeader.Margin = new Padding(0);
            groupHeader.Name = "groupHeader";
            groupHeader.Padding = new Padding(8);
            groupHeader.RightToLeft = RightToLeft.Yes;
            groupHeader.Size = new Size(1412, 140);
            groupHeader.TabIndex = 2;
            groupHeader.TabStop = false;
            groupHeader.Text = "بيانات التسوية";
            // 
            // lblAdjustmentNo
            // 
            lblAdjustmentNo.AutoSize = true;
            lblAdjustmentNo.Font = new Font("Tahoma", 10F);
            lblAdjustmentNo.ForeColor = Color.FromArgb(33, 37, 41);
            lblAdjustmentNo.Location = new Point(1040, 34);
            lblAdjustmentNo.Name = "lblAdjustmentNo";
            lblAdjustmentNo.Size = new Size(121, 24);
            lblAdjustmentNo.TabIndex = 0;
            lblAdjustmentNo.Text = "رقم المستند:";
            // 
            // txtAdjustmentNo
            // 
            txtAdjustmentNo.BackColor = Color.White;
            txtAdjustmentNo.Font = new Font("Tahoma", 10F);
            txtAdjustmentNo.Location = new Point(880, 31);
            txtAdjustmentNo.Name = "txtAdjustmentNo";
            txtAdjustmentNo.ReadOnly = true;
            txtAdjustmentNo.Size = new Size(150, 32);
            txtAdjustmentNo.TabIndex = 1;
            txtAdjustmentNo.TabStop = false;
            txtAdjustmentNo.TextAlign = HorizontalAlignment.Center;
            // 
            // lblWarehouseReq
            // 
            lblWarehouseReq.AutoSize = true;
            lblWarehouseReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblWarehouseReq.ForeColor = Color.Red;
            lblWarehouseReq.Location = new Point(722, 34);
            lblWarehouseReq.Name = "lblWarehouseReq";
            lblWarehouseReq.Size = new Size(23, 24);
            lblWarehouseReq.TabIndex = 20;
            lblWarehouseReq.Text = "*";
            // 
            // lblWarehouse
            // 
            lblWarehouse.AutoSize = true;
            lblWarehouse.Font = new Font("Tahoma", 10F);
            lblWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
            lblWarehouse.Location = new Point(740, 34);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(98, 24);
            lblWarehouse.TabIndex = 2;
            lblWarehouse.Text = "المستودع:";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.BackColor = Color.White;
            cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouse.FlatStyle = FlatStyle.Flat;
            cmbWarehouse.Font = new Font("Tahoma", 10F);
            cmbWarehouse.FormattingEnabled = true;
            cmbWarehouse.Location = new Point(516, 31);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(200, 32);
            cmbWarehouse.TabIndex = 3;
            // 
            // lblAdjustmentTypeReq
            // 
            lblAdjustmentTypeReq.AutoSize = true;
            lblAdjustmentTypeReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblAdjustmentTypeReq.ForeColor = Color.Red;
            lblAdjustmentTypeReq.Location = new Point(253, 34);
            lblAdjustmentTypeReq.Name = "lblAdjustmentTypeReq";
            lblAdjustmentTypeReq.Size = new Size(23, 24);
            lblAdjustmentTypeReq.TabIndex = 21;
            lblAdjustmentTypeReq.Text = "*";
            // 
            // lblAdjustmentType
            // 
            lblAdjustmentType.AutoSize = true;
            lblAdjustmentType.Font = new Font("Tahoma", 10F);
            lblAdjustmentType.ForeColor = Color.FromArgb(33, 37, 41);
            lblAdjustmentType.Location = new Point(271, 34);
            lblAdjustmentType.Name = "lblAdjustmentType";
            lblAdjustmentType.Size = new Size(115, 24);
            lblAdjustmentType.TabIndex = 4;
            lblAdjustmentType.Text = "نوع التسوية:";
            // 
            // flpAdjustmentTypes
            // 
            flpAdjustmentTypes.BackColor = Color.FromArgb(170, 220, 170);
            flpAdjustmentTypes.Controls.Add(rbTypeAddition);
            flpAdjustmentTypes.Controls.Add(rbTypeDeduction);
            flpAdjustmentTypes.Controls.Add(rbTypeCorrection);
            flpAdjustmentTypes.Controls.Add(rbTypeOpening);
            flpAdjustmentTypes.Location = new Point(8, 68);
            flpAdjustmentTypes.Name = "flpAdjustmentTypes";
            flpAdjustmentTypes.Size = new Size(545, 32);
            flpAdjustmentTypes.TabIndex = 5;
            flpAdjustmentTypes.WrapContents = false;
            // 
            // rbTypeAddition
            // 
            rbTypeAddition.AutoSize = true;
            rbTypeAddition.BackColor = Color.FromArgb(170, 220, 170);
            rbTypeAddition.Font = new Font("Tahoma", 10F);
            rbTypeAddition.ForeColor = Color.FromArgb(33, 37, 41);
            rbTypeAddition.Location = new Point(462, 3);
            rbTypeAddition.Margin = new Padding(3, 3, 8, 0);
            rbTypeAddition.Name = "rbTypeAddition";
            rbTypeAddition.Size = new Size(80, 28);
            rbTypeAddition.TabIndex = 0;
            rbTypeAddition.TabStop = true;
            rbTypeAddition.Text = "إضافة";
            rbTypeAddition.UseVisualStyleBackColor = false;
            rbTypeAddition.CheckedChanged += rbType_CheckedChanged;
            // 
            // rbTypeDeduction
            // 
            rbTypeDeduction.AutoSize = true;
            rbTypeDeduction.BackColor = Color.FromArgb(170, 220, 170);
            rbTypeDeduction.Font = new Font("Tahoma", 10F);
            rbTypeDeduction.ForeColor = Color.FromArgb(33, 37, 41);
            rbTypeDeduction.Location = new Point(374, 3);
            rbTypeDeduction.Margin = new Padding(3, 3, 8, 0);
            rbTypeDeduction.Name = "rbTypeDeduction";
            rbTypeDeduction.Size = new Size(77, 28);
            rbTypeDeduction.TabIndex = 1;
            rbTypeDeduction.TabStop = true;
            rbTypeDeduction.Text = "خصم";
            rbTypeDeduction.UseVisualStyleBackColor = false;
            rbTypeDeduction.CheckedChanged += rbType_CheckedChanged;
            // 
            // rbTypeCorrection
            // 
            rbTypeCorrection.AutoSize = true;
            rbTypeCorrection.BackColor = Color.FromArgb(170, 220, 170);
            rbTypeCorrection.Font = new Font("Tahoma", 10F);
            rbTypeCorrection.ForeColor = Color.FromArgb(33, 37, 41);
            rbTypeCorrection.Location = new Point(272, 3);
            rbTypeCorrection.Margin = new Padding(3, 3, 8, 0);
            rbTypeCorrection.Name = "rbTypeCorrection";
            rbTypeCorrection.Size = new Size(91, 28);
            rbTypeCorrection.TabIndex = 2;
            rbTypeCorrection.TabStop = true;
            rbTypeCorrection.Text = "تصحيح";
            rbTypeCorrection.UseVisualStyleBackColor = false;
            rbTypeCorrection.CheckedChanged += rbType_CheckedChanged;
            // 
            // rbTypeOpening
            // 
            rbTypeOpening.AutoSize = true;
            rbTypeOpening.BackColor = Color.FromArgb(170, 220, 170);
            rbTypeOpening.Font = new Font("Tahoma", 10F);
            rbTypeOpening.ForeColor = Color.FromArgb(33, 37, 41);
            rbTypeOpening.Location = new Point(114, 3);
            rbTypeOpening.Margin = new Padding(3, 3, 8, 0);
            rbTypeOpening.Name = "rbTypeOpening";
            rbTypeOpening.Size = new Size(147, 28);
            rbTypeOpening.TabIndex = 3;
            rbTypeOpening.TabStop = true;
            rbTypeOpening.Text = "رصيد افتتاحي";
            rbTypeOpening.UseVisualStyleBackColor = false;
            rbTypeOpening.CheckedChanged += rbType_CheckedChanged;
            // 
            // lblAdjustmentTypeHint
            // 
            lblAdjustmentTypeHint.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblAdjustmentTypeHint.ForeColor = Color.FromArgb(108, 117, 125);
            lblAdjustmentTypeHint.Location = new Point(8, 104);
            lblAdjustmentTypeHint.Name = "lblAdjustmentTypeHint";
            lblAdjustmentTypeHint.Size = new Size(545, 24);
            lblAdjustmentTypeHint.TabIndex = 23;
            lblAdjustmentTypeHint.Text = "اختر نوع التسوية لعرض شرحه";
            lblAdjustmentTypeHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblReasonReq
            // 
            lblReasonReq.AutoSize = true;
            lblReasonReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblReasonReq.ForeColor = Color.Red;
            lblReasonReq.Location = new Point(1038, 71);
            lblReasonReq.Name = "lblReasonReq";
            lblReasonReq.Size = new Size(23, 24);
            lblReasonReq.TabIndex = 22;
            lblReasonReq.Text = "*";
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Tahoma", 10F);
            lblReason.ForeColor = Color.FromArgb(33, 37, 41);
            lblReason.Location = new Point(1056, 71);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(75, 24);
            lblReason.TabIndex = 6;
            lblReason.Text = "السبب:";
            // 
            // txtReason
            // 
            txtReason.BackColor = Color.White;
            txtReason.Font = new Font("Tahoma", 10F);
            txtReason.Location = new Point(702, 68);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(330, 32);
            txtReason.TabIndex = 7;
            txtReason.TextAlign = HorizontalAlignment.Center;
            // 
            // gbTotals
            // 
            gbTotals.BackColor = Color.FromArgb(170, 220, 170);
            gbTotals.Controls.Add(label1);
            gbTotals.Controls.Add(lblLinesCount);
            gbTotals.Controls.Add(lblTotalsDiffTitle);
            gbTotals.Controls.Add(lblTotalsDiff);
            gbTotals.Controls.Add(lblTotalsValueTitle);
            gbTotals.Controls.Add(txtTotalsValue);
            gbTotals.Dock = DockStyle.Bottom;
            gbTotals.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbTotals.ForeColor = Color.FromArgb(33, 37, 41);
            gbTotals.Location = new Point(0, 704);
            gbTotals.Margin = new Padding(0);
            gbTotals.Name = "gbTotals";
            gbTotals.Padding = new Padding(8);
            gbTotals.Size = new Size(1412, 76);
            gbTotals.TabIndex = 3;
            gbTotals.TabStop = false;
            gbTotals.Text = "الإجماليات";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(33, 37, 41);
            label1.Location = new Point(1180, 24);
            label1.Name = "label1";
            label1.Size = new Size(111, 24);
            label1.TabIndex = 0;
            label1.Text = "عدد البنود:";
            // 
            // lblLinesCount
            // 
            lblLinesCount.AutoSize = true;
            lblLinesCount.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblLinesCount.ForeColor = Color.FromArgb(33, 37, 41);
            lblLinesCount.Location = new Point(1130, 24);
            lblLinesCount.Name = "lblLinesCount";
            lblLinesCount.Size = new Size(23, 24);
            lblLinesCount.TabIndex = 1;
            lblLinesCount.Text = "0";
            // 
            // lblTotalsDiffTitle
            // 
            lblTotalsDiffTitle.AutoSize = true;
            lblTotalsDiffTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblTotalsDiffTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalsDiffTitle.Location = new Point(900, 24);
            lblTotalsDiffTitle.Name = "lblTotalsDiffTitle";
            lblTotalsDiffTitle.Size = new Size(200, 24);
            lblTotalsDiffTitle.TabIndex = 2;
            lblTotalsDiffTitle.Text = "إجمالي فرق الكمية:";
            // 
            // lblTotalsDiff
            // 
            lblTotalsDiff.AutoSize = true;
            lblTotalsDiff.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblTotalsDiff.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalsDiff.Location = new Point(812, 24);
            lblTotalsDiff.Name = "lblTotalsDiff";
            lblTotalsDiff.Size = new Size(68, 24);
            lblTotalsDiff.TabIndex = 3;
            lblTotalsDiff.Text = "0.000";
            // 
            // lblTotalsValueTitle
            // 
            lblTotalsValueTitle.AutoSize = true;
            lblTotalsValueTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblTotalsValueTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalsValueTitle.Location = new Point(600, 24);
            lblTotalsValueTitle.Name = "lblTotalsValueTitle";
            lblTotalsValueTitle.Size = new Size(122, 24);
            lblTotalsValueTitle.TabIndex = 4;
            lblTotalsValueTitle.Text = "قيمة الفرق:";
            // 
            // txtTotalsValue
            // 
            txtTotalsValue.BackColor = Color.White;
            txtTotalsValue.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            txtTotalsValue.Location = new Point(420, 21);
            txtTotalsValue.Name = "txtTotalsValue";
            txtTotalsValue.ReadOnly = true;
            txtTotalsValue.Size = new Size(170, 32);
            txtTotalsValue.TabIndex = 5;
            txtTotalsValue.TabStop = false;
            txtTotalsValue.Text = "0.00";
            txtTotalsValue.TextAlign = HorizontalAlignment.Center;
            // 
            // gbEntry
            // 
            gbEntry.BackColor = Color.FromArgb(170, 220, 170);
            gbEntry.Controls.Add(pnlLineEntry);
            gbEntry.Dock = DockStyle.Top;
            gbEntry.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbEntry.ForeColor = Color.FromArgb(33, 37, 41);
            gbEntry.Location = new Point(0, 254);
            gbEntry.Margin = new Padding(0);
            gbEntry.Name = "gbEntry";
            gbEntry.Padding = new Padding(8);
            gbEntry.Size = new Size(1412, 149);
            gbEntry.TabIndex = 5;
            gbEntry.TabStop = false;
            gbEntry.Text = "إضافة صنف";
            // 
            // pnlLineEntry
            // 
            pnlLineEntry.BackColor = Color.FromArgb(170, 220, 170);
            pnlLineEntry.BorderStyle = BorderStyle.FixedSingle;
            pnlLineEntry.Controls.Add(lblEntryProduct);
            pnlLineEntry.Controls.Add(txtEntryProduct);
            pnlLineEntry.Controls.Add(txtBarcodeEntry);
            pnlLineEntry.Controls.Add(lblEntryUnitCaption);
            pnlLineEntry.Controls.Add(cmbEntryUnit);
            pnlLineEntry.Controls.Add(lblEntryExpected);
            pnlLineEntry.Controls.Add(txtEntryExpected);
            pnlLineEntry.Controls.Add(lblEntryActual);
            pnlLineEntry.Controls.Add(txtEntryActual);
            pnlLineEntry.Controls.Add(lblEntryUnitCost);
            pnlLineEntry.Controls.Add(txtEntryUnitCost);
            pnlLineEntry.Controls.Add(lblEntryDiffCaption);
            pnlLineEntry.Controls.Add(txtEntryDiff);
            pnlLineEntry.Controls.Add(lblEntryProductId);
            pnlLineEntry.Controls.Add(txtEntryProductId);
            pnlLineEntry.Controls.Add(lblExpiryCaption);
            pnlLineEntry.Controls.Add(dtpExpiry);
            pnlLineEntry.Controls.Add(lblExpiryChoiceCaption);
            pnlLineEntry.Controls.Add(cmbExpiryChoice);
            pnlLineEntry.Controls.Add(btnAddLine);
            pnlLineEntry.Dock = DockStyle.Fill;
            pnlLineEntry.Location = new Point(8, 33);
            pnlLineEntry.Margin = new Padding(0);
            pnlLineEntry.Name = "pnlLineEntry";
            pnlLineEntry.Size = new Size(1396, 108);
            pnlLineEntry.TabIndex = 0;
            // 
            // lblEntryProduct
            // 
            lblEntryProduct.BorderStyle = BorderStyle.FixedSingle;
            lblEntryProduct.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryProduct.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryProduct.Location = new Point(1285, 70);
            lblEntryProduct.Name = "lblEntryProduct";
            lblEntryProduct.Size = new Size(100, 32);
            lblEntryProduct.TabIndex = 7;
            lblEntryProduct.Text = "الصنف:";
            lblEntryProduct.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntryProduct
            // 
            txtEntryProduct.BackColor = Color.White;
            txtEntryProduct.Font = new Font("Tahoma", 10F);
            txtEntryProduct.Location = new Point(881, 70);
            txtEntryProduct.Name = "txtEntryProduct";
            txtEntryProduct.ReadOnly = true;
            txtEntryProduct.Size = new Size(394, 32);
            txtEntryProduct.TabIndex = 13;
            txtEntryProduct.TabStop = false;
            txtEntryProduct.TextAlign = HorizontalAlignment.Center;
            // 
            // txtBarcodeEntry
            // 
            txtBarcodeEntry.BackColor = Color.White;
            txtBarcodeEntry.Font = new Font("Tahoma", 10F);
            txtBarcodeEntry.Location = new Point(1171, 32);
            txtBarcodeEntry.Name = "txtBarcodeEntry";
            txtBarcodeEntry.PlaceholderText = "باركود الوحدة — أو Enter للاختيار";
            txtBarcodeEntry.Size = new Size(181, 32);
            txtBarcodeEntry.TabIndex = 0;
            txtBarcodeEntry.TextAlign = HorizontalAlignment.Center;
            // 
            // lblEntryExpected
            // 
            lblEntryExpected.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryExpected.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryExpected.Location = new Point(751, 8);
            lblEntryExpected.Name = "lblEntryExpected";
            lblEntryExpected.Size = new Size(120, 22);
            lblEntryExpected.TabIndex = 8;
            lblEntryExpected.Text = "الكمية المتوقعة:";
            lblEntryExpected.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntryExpected
            // 
            txtEntryExpected.BackColor = Color.White;
            txtEntryExpected.Font = new Font("Tahoma", 10F);
            txtEntryExpected.Location = new Point(751, 34);
            txtEntryExpected.Name = "txtEntryExpected";
            txtEntryExpected.Size = new Size(120, 32);
            txtEntryExpected.TabIndex = 1;
            txtEntryExpected.TextAlign = HorizontalAlignment.Center;
            // 
            // lblEntryActual
            // 
            lblEntryActual.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryActual.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryActual.Location = new Point(621, 8);
            lblEntryActual.Name = "lblEntryActual";
            lblEntryActual.Size = new Size(120, 22);
            lblEntryActual.TabIndex = 9;
            lblEntryActual.Text = "الكمية الفعلية:";
            lblEntryActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntryActual
            // 
            txtEntryActual.BackColor = Color.White;
            txtEntryActual.Font = new Font("Tahoma", 10F);
            txtEntryActual.Location = new Point(621, 34);
            txtEntryActual.Name = "txtEntryActual";
            txtEntryActual.Size = new Size(120, 32);
            txtEntryActual.TabIndex = 2;
            txtEntryActual.TextAlign = HorizontalAlignment.Center;
            // 
            // lblEntryUnitCost
            // 
            lblEntryUnitCost.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryUnitCost.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryUnitCost.Location = new Point(491, 8);
            lblEntryUnitCost.Name = "lblEntryUnitCost";
            lblEntryUnitCost.Size = new Size(120, 22);
            lblEntryUnitCost.TabIndex = 10;
            lblEntryUnitCost.Text = "تكلفة الوحدة:";
            lblEntryUnitCost.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntryUnitCost
            // 
            txtEntryUnitCost.BackColor = Color.White;
            txtEntryUnitCost.Font = new Font("Tahoma", 10F);
            txtEntryUnitCost.Location = new Point(491, 34);
            txtEntryUnitCost.Name = "txtEntryUnitCost";
            txtEntryUnitCost.Size = new Size(120, 32);
            txtEntryUnitCost.TabIndex = 3;
            txtEntryUnitCost.TextAlign = HorizontalAlignment.Center;
            // 
            // lblEntryDiffCaption
            // 
            lblEntryDiffCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryDiffCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryDiffCaption.Location = new Point(751, 74);
            lblEntryDiffCaption.Name = "lblEntryDiffCaption";
            lblEntryDiffCaption.Size = new Size(120, 24);
            lblEntryDiffCaption.TabIndex = 14;
            lblEntryDiffCaption.Text = "الفرق:";
            lblEntryDiffCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntryDiff
            // 
            txtEntryDiff.BackColor = Color.White;
            txtEntryDiff.Font = new Font("Tahoma", 10F);
            txtEntryDiff.Location = new Point(621, 70);
            txtEntryDiff.Name = "txtEntryDiff";
            txtEntryDiff.ReadOnly = true;
            txtEntryDiff.Size = new Size(120, 32);
            txtEntryDiff.TabIndex = 15;
            txtEntryDiff.TabStop = false;
            txtEntryDiff.Text = "0.000";
            txtEntryDiff.TextAlign = HorizontalAlignment.Center;
            // 
            // lblEntryProductId
            // 
            lblEntryProductId.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblEntryProductId.ForeColor = Color.FromArgb(108, 117, 125);
            lblEntryProductId.Location = new Point(491, 74);
            lblEntryProductId.Name = "lblEntryProductId";
            lblEntryProductId.Size = new Size(120, 24);
            lblEntryProductId.TabIndex = 18;
            lblEntryProductId.Text = "رقم الصنف:";
            lblEntryProductId.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntryProductId
            // 
            txtEntryProductId.BackColor = SystemColors.Control;
            txtEntryProductId.Enabled = false;
            txtEntryProductId.Font = new Font("Tahoma", 10F);
            txtEntryProductId.Location = new Point(341, 70);
            txtEntryProductId.Name = "txtEntryProductId";
            txtEntryProductId.ReadOnly = true;
            txtEntryProductId.Size = new Size(140, 32);
            txtEntryProductId.TabIndex = 19;
            txtEntryProductId.TabStop = false;
            txtEntryProductId.TextAlign = HorizontalAlignment.Center;
            toolTip1.SetToolTip(txtEntryProductId, "رقم الصنف في قاعدة البيانات");
            // 
            // lblExpiryCaption
            // 
            lblExpiryCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblExpiryCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblExpiryCaption.Location = new Point(211, 8);
            lblExpiryCaption.Name = "lblExpiryCaption";
            lblExpiryCaption.Size = new Size(140, 22);
            lblExpiryCaption.TabIndex = 12;
            lblExpiryCaption.Text = "تاريخ الانتهاء";
            lblExpiryCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpExpiry
            // 
            dtpExpiry.BackColor = Color.White;
            dtpExpiry.CalendarMonthBackground = Color.White;
            dtpExpiry.Font = new Font("Tahoma", 10F);
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Location = new Point(211, 34);
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Size = new Size(140, 32);
            dtpExpiry.TabIndex = 5;
            // 
            // lblExpiryChoiceCaption
            // 
            lblExpiryChoiceCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblExpiryChoiceCaption.ForeColor = Color.FromArgb(108, 117, 125);
            lblExpiryChoiceCaption.Location = new Point(361, 8);
            lblExpiryChoiceCaption.Name = "lblExpiryChoiceCaption";
            lblExpiryChoiceCaption.Size = new Size(120, 22);
            lblExpiryChoiceCaption.TabIndex = 11;
            lblExpiryChoiceCaption.Text = "هل ينتهي؟";
            lblExpiryChoiceCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAddLine
            // 
            btnAddLine.AutoSize = true;
            btnAddLine.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddLine.BackColor = Color.FromArgb(13, 110, 253);
            btnAddLine.Cursor = Cursors.Hand;
            btnAddLine.FlatAppearance.BorderSize = 0;
            btnAddLine.FlatStyle = FlatStyle.Flat;
            btnAddLine.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnAddLine.ForeColor = Color.White;
            btnAddLine.Location = new Point(21, 32);
            btnAddLine.MaximumSize = new Size(0, 35);
            btnAddLine.MinimumSize = new Size(0, 35);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Padding = new Padding(12, 0, 12, 0);
            btnAddLine.Size = new Size(184, 35);
            btnAddLine.TabIndex = 6;
            btnAddLine.Text = "➕ إضافة صنف";
            btnAddLine.UseVisualStyleBackColor = false;
            btnAddLine.Click += btnAddLine_Click;
            // 
            // groupLines
            // 
            groupLines.BackColor = Color.FromArgb(170, 220, 170);
            groupLines.Controls.Add(dgvLines);
            groupLines.Controls.Add(lblEmpty);
            groupLines.Dock = DockStyle.Fill;
            groupLines.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            groupLines.ForeColor = Color.FromArgb(33, 37, 41);
            groupLines.Location = new Point(0, 403);
            groupLines.Margin = new Padding(0);
            groupLines.Name = "groupLines";
            groupLines.Padding = new Padding(8);
            groupLines.RightToLeft = RightToLeft.Yes;
            groupLines.Size = new Size(1412, 301);
            groupLines.TabIndex = 4;
            groupLines.TabStop = false;
            groupLines.Text = "أصناف التسوية";
            // 
            // dgvLines
            // 
            dgvLines.AllowUserToAddRows = false;
            dgvLines.AllowUserToDeleteRows = false;
            dgvLines.AllowUserToOrderColumns = true;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 252, 245);
            dgvLines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLines.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvLines.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle5.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvLines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvLines.ColumnHeadersHeight = 45;
            dgvLines.ContextMenuStrip = cmsLines;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvLines.DefaultCellStyle = dataGridViewCellStyle6;
            dgvLines.Dock = DockStyle.Fill;
            dgvLines.EnableHeadersVisualStyles = false;
            dgvLines.GridColor = Color.FromArgb(205, 225, 205);
            dgvLines.Location = new Point(8, 33);
            dgvLines.Margin = new Padding(0);
            dgvLines.MultiSelect = false;
            dgvLines.Name = "dgvLines";
            dgvLines.ReadOnly = true;
            dgvLines.RowHeadersVisible = false;
            dgvLines.RowHeadersWidth = 62;
            dgvLines.RowTemplate.Height = 32;
            dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLines.Size = new Size(1396, 260);
            dgvLines.TabIndex = 1;
            dgvLines.TabStop = false;
            // 
            // lblEmpty
            // 
            lblEmpty.BackColor = Color.Transparent;
            lblEmpty.Dock = DockStyle.Fill;
            lblEmpty.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            lblEmpty.ForeColor = Color.FromArgb(33, 37, 41);
            lblEmpty.Location = new Point(8, 33);
            lblEmpty.Margin = new Padding(0);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Size = new Size(1396, 260);
            lblEmpty.TabIndex = 2;
            lblEmpty.Text = "لا توجد بنود في هذه التسوية";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Visible = false;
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
            tlpRoot.Size = new Size(1412, 780);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(groupLines);
            pnlContent.Controls.Add(gbTotals);
            pnlContent.Controls.Add(gbEntry);
            pnlContent.Controls.Add(groupHeader);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(lblMode);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1412, 780);
            pnlContent.TabIndex = 0;
            // 
            // frmAddUpdateInventoryAdjustment
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            CancelButton = btnClose;
            ClientSize = new Size(1412, 780);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = true;
            MinimizeBox = true;
            Name = "frmAddUpdateInventoryAdjustment";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسوية مخزون جديدة";
            Load += frmInventoryAdjustmentEditor_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            cmsLines.ResumeLayout(false);
            gbToolbar.ResumeLayout(false);
            gbToolbar.PerformLayout();
            groupHeader.ResumeLayout(false);
            groupHeader.PerformLayout();
            flpAdjustmentTypes.ResumeLayout(false);
            flpAdjustmentTypes.PerformLayout();
            gbTotals.ResumeLayout(false);
            gbTotals.PerformLayout();
            gbEntry.ResumeLayout(false);
            pnlLineEntry.ResumeLayout(false);
            pnlLineEntry.PerformLayout();
            groupLines.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #region Fields
        private ErrorProvider errorProvider;
        private ToolTip toolTip1;
        private ToolTip liveTip;
        private ContextMenuStrip cmsLines;
        private ToolStripMenuItem miCopyCell;
        private ToolStripMenuItem miRefresh;
        private Label lblMode;
        private GroupBox gbToolbar;
        private Button btnNew;
        private Button btnSaveDraft;
        private Button btnPost;
        private Button btnClose;
        private GroupBox groupHeader;
        private Label lblAdjustmentNo;
        private TextBox txtAdjustmentNo;
        private Label lblWarehouse;
        private Label lblWarehouseReq;
        private ComboBox cmbWarehouse;
        private CheckBox chkDefaultWarehouse;
        private Label lblAdjustmentType;
        private Label lblAdjustmentTypeReq;
        private FlowLayoutPanel flpAdjustmentTypes;
        private RadioButton rbTypeAddition;
        private RadioButton rbTypeDeduction;
        private RadioButton rbTypeCorrection;
        private RadioButton rbTypeOpening;
        private Label lblAdjustmentTypeHint;
        private Label lblReason;
        private Label lblReasonReq;
        private TextBox txtReason;
        private GroupBox gbTotals;
        private Label label1;
        private Label lblLinesCount;
        private Label lblTotalsDiffTitle;
        private Label lblTotalsDiff;
        private Label lblTotalsValueTitle;
        private TextBox txtTotalsValue;
        private GroupBox gbEntry;
        private GroupBox groupLines;
        private DataGridView dgvLines;
        private Label lblEmpty;
        private Panel pnlLineEntry;
        private Label lblEntryProduct;
        private TextBox txtEntryProduct;
        private TextBox txtBarcodeEntry;
        private Label lblEntryExpected;
        private TextBox txtEntryExpected;
        private Label lblEntryActual;
        private TextBox txtEntryActual;
        private Label lblEntryUnitCost;
        private TextBox txtEntryUnitCost;
        private Label lblEntryDiffCaption;
        private TextBox txtEntryDiff;
        private Label lblEntryProductId;
        private TextBox txtEntryProductId;
        private Label lblExpiryCaption;
        private DateTimePicker dtpExpiry;
        private Label lblExpiryChoiceCaption;
        private ComboBox cmbExpiryChoice;
        private Button btnAddLine;
        private Label lblEntryUnitCaption;
        private ComboBox cmbEntryUnit;
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
        #endregion
    }
}
