namespace SalesSystem.Desktop.Screens.Expenses.Forms;

partial class frmCRUDCExpensesMaster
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        cmsRows = new ContextMenuStrip(components);
        cmsView = new ToolStripMenuItem();
        cmsPost = new ToolStripMenuItem();
        cmsCancel = new ToolStripMenuItem();
        cmsDelete = new ToolStripMenuItem();
        cmsSeparator = new ToolStripSeparator();
        cmsRefresh = new ToolStripMenuItem();
        lblMode = new Label();
        pnlFields = new Panel();
        gbDocument = new GroupBox();
        lblExpenseNo = new Label();
        txtExpenseNo = new TextBox();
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
        lblStatus = new Label();
        lblStatusValue = new Label();
        lblNotes = new Label();
        lblNotesReq = new Label();
        txtNotes = new TextBox();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnPost = new Button();
        btnCancelDocument = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblFilterBy = new Label();
        cbFilterBy = new ComboBox();
        txtFilterValue = new TextBox();
        lblStatusFilter = new Label();
        cbStatus = new ComboBox();
        chkOnlyCancelled = new CheckBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        pnlGrid = new Panel();
        dgvMain = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colExpenseNo = new DataGridViewTextBoxColumn();
        colExpenseDate = new DataGridViewTextBoxColumn();
        colCashBoxName = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colNotes = new DataGridViewTextBoxColumn();
        colStatusName = new DataGridViewTextBoxColumn();
        lblEmpty = new Label();
        pnlSummary = new Panel();
        lblSummary = new Label();
        toolTip = new ToolTip(components);
        liveTip = new ToolTip(components);
        errorProvider = new ErrorProvider(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        btnRange30 = new Button();
        btnRangeMonth = new Button();
        btnRangeToday = new Button();
        cmsRows.SuspendLayout();
        pnlFields.SuspendLayout();
        gbDocument.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMain).BeginInit();
        pnlSummary.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // cmsRows
        // 
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { cmsView, cmsPost, cmsCancel, cmsDelete, cmsSeparator, cmsRefresh });
        cmsRows.Name = "cmsRows";
        cmsRows.RightToLeft = RightToLeft.Yes;
        cmsRows.Size = new Size(237, 170);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // cmsView
        // 
        cmsView.Name = "cmsView";
        cmsView.Size = new Size(236, 32);
        cmsView.Text = "👁 عرض في المحرر";
        cmsView.Click += cmsView_Click;
        // 
        // cmsPost
        // 
        cmsPost.Name = "cmsPost";
        cmsPost.Size = new Size(236, 32);
        cmsPost.Text = "📤 ترحيل";
        cmsPost.Click += cmsPost_Click;
        // 
        // cmsCancel
        // 
        cmsCancel.Name = "cmsCancel";
        cmsCancel.Size = new Size(236, 32);
        cmsCancel.Text = "🚫 إلغاء المستند";
        cmsCancel.Click += cmsCancel_Click;
        // 
        // cmsDelete
        // 
        cmsDelete.Name = "cmsDelete";
        cmsDelete.Size = new Size(236, 32);
        cmsDelete.Text = "🗑 حذف";
        cmsDelete.Click += cmsDelete_Click;
        // 
        // cmsSeparator
        // 
        cmsSeparator.Name = "cmsSeparator";
        cmsSeparator.Size = new Size(233, 6);
        // 
        // cmsRefresh
        // 
        cmsRefresh.Name = "cmsRefresh";
        cmsRefresh.Size = new Size(236, 32);
        cmsRefresh.Text = "🔄 تحديث (F5)";
        cmsRefresh.Click += cmsRefresh_Click;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1432, 50);
        lblMode.TabIndex = 0;
        lblMode.Text = "(( إدارة المصروفات ))";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFields
        // 
        pnlFields.Controls.Add(gbDocument);
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 50);
        pnlFields.Name = "pnlFields";
        pnlFields.Padding = new Padding(6, 4, 6, 4);
        pnlFields.Size = new Size(1432, 210);
        pnlFields.TabIndex = 1;
        // 
        // gbDocument
        // 
        gbDocument.BackColor = Color.FromArgb(170, 220, 170);
        gbDocument.Controls.Add(lblExpenseNo);
        gbDocument.Controls.Add(txtExpenseNo);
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
        gbDocument.Controls.Add(lblStatus);
        gbDocument.Controls.Add(lblStatusValue);
        gbDocument.Controls.Add(lblNotes);
        gbDocument.Controls.Add(lblNotesReq);
        gbDocument.Controls.Add(txtNotes);
        gbDocument.Dock = DockStyle.Fill;
        gbDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbDocument.ForeColor = Color.FromArgb(33, 37, 41);
        gbDocument.Location = new Point(6, 4);
        gbDocument.Name = "gbDocument";
        gbDocument.Padding = new Padding(10, 4, 10, 4);
        gbDocument.Size = new Size(1420, 202);
        gbDocument.TabIndex = 0;
        gbDocument.TabStop = false;
        gbDocument.Text = "بيانات المصروف";
        // 
        // lblExpenseNo
        // 
        lblExpenseNo.AutoSize = true;
        lblExpenseNo.Location = new Point(1118, 48);
        lblExpenseNo.Name = "lblExpenseNo";
        lblExpenseNo.Size = new Size(138, 24);
        lblExpenseNo.TabIndex = 0;
        lblExpenseNo.Text = "رقم المصروف";
        // 
        // txtExpenseNo
        // 
        txtExpenseNo.BackColor = Color.White;
        txtExpenseNo.Location = new Point(1125, 74);
        txtExpenseNo.Name = "txtExpenseNo";
        txtExpenseNo.ReadOnly = true;
        txtExpenseNo.Size = new Size(124, 32);
        txtExpenseNo.TabIndex = 0;
        txtExpenseNo.TabStop = false;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(1008, 48);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(70, 24);
        lblDate.TabIndex = 0;
        lblDate.Text = "التاريخ";
        // 
        // dtpDate
        // 
        dtpDate.BackColor = Color.White;
        dtpDate.Font = new Font("Tahoma", 10F);
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(965, 74);
        dtpDate.Name = "dtpDate";
        dtpDate.RightToLeft = RightToLeft.Yes;
        dtpDate.Size = new Size(156, 32);
        dtpDate.TabIndex = 0;
        // 
        // lblCashBox
        // 
        lblCashBox.AutoSize = true;
        lblCashBox.Location = new Point(793, 47);
        lblCashBox.Name = "lblCashBox";
        lblCashBox.Size = new Size(94, 24);
        lblCashBox.TabIndex = 0;
        lblCashBox.Text = "الصندوق";
        // 
        // lblCashBoxReq
        // 
        lblCashBoxReq.AutoSize = true;
        lblCashBoxReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCashBoxReq.ForeColor = Color.Red;
        lblCashBoxReq.Location = new Point(773, 49);
        lblCashBoxReq.Name = "lblCashBoxReq";
        lblCashBoxReq.Size = new Size(23, 24);
        lblCashBoxReq.TabIndex = 0;
        lblCashBoxReq.Text = "*";
        // 
        // cmbCashBox
        // 
        cmbCashBox.BackColor = Color.White;
        cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCashBox.FlatStyle = FlatStyle.Flat;
        cmbCashBox.Font = new Font("Tahoma", 10F);
        cmbCashBox.Location = new Point(723, 75);
        cmbCashBox.Name = "cmbCashBox";
        cmbCashBox.Size = new Size(235, 32);
        cmbCashBox.TabIndex = 1;
        // 
        // chkDefaultCashBox
        // 
        chkDefaultCashBox.AutoSize = true;
        chkDefaultCashBox.BackColor = Color.FromArgb(170, 220, 170);
        chkDefaultCashBox.Cursor = Cursors.Hand;
        chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultCashBox.ForeColor = Color.FromArgb(14, 82, 52);
        chkDefaultCashBox.Location = new Point(773, 22);
        chkDefaultCashBox.Name = "chkDefaultCashBox";
        chkDefaultCashBox.Size = new Size(112, 26);
        chkDefaultCashBox.TabIndex = 4;
        chkDefaultCashBox.Text = "افتراضي";
        toolTip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultCashBox.UseVisualStyleBackColor = false;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(599, 48);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(66, 24);
        lblAmount.TabIndex = 0;
        lblAmount.Text = "المبلغ";
        // 
        // lblAmountReq
        // 
        lblAmountReq.AutoSize = true;
        lblAmountReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblAmountReq.ForeColor = Color.Red;
        lblAmountReq.Location = new Point(581, 48);
        lblAmountReq.Name = "lblAmountReq";
        lblAmountReq.Size = new Size(23, 24);
        lblAmountReq.TabIndex = 0;
        lblAmountReq.Text = "*";
        // 
        // numAmount
        // 
        numAmount.BackColor = Color.White;
        numAmount.DecimalPlaces = 2;
        numAmount.Font = new Font("Tahoma", 10F);
        numAmount.Location = new Point(547, 74);
        numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.RightToLeft = RightToLeft.Yes;
        numAmount.Size = new Size(170, 32);
        numAmount.TabIndex = 2;
        numAmount.TextAlign = HorizontalAlignment.Center;
        numAmount.ThousandsSeparator = true;
        numAmount.ValueChanged += numAmount_ValueChanged;
        // 
        // lblNetTotal
        // 
        lblNetTotal.AutoSize = true;
        lblNetTotal.Location = new Point(385, 48);
        lblNetTotal.Name = "lblNetTotal";
        lblNetTotal.Size = new Size(132, 24);
        lblNetTotal.TabIndex = 0;
        lblNetTotal.Text = "صافي المبلغ";
        // 
        // lblNetTotalValue
        // 
        lblNetTotalValue.BackColor = Color.White;
        lblNetTotalValue.BorderStyle = BorderStyle.FixedSingle;
        lblNetTotalValue.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        lblNetTotalValue.ForeColor = Color.FromArgb(14, 82, 52);
        lblNetTotalValue.Location = new Point(361, 74);
        lblNetTotalValue.Name = "lblNetTotalValue";
        lblNetTotalValue.Size = new Size(180, 32);
        lblNetTotalValue.TabIndex = 0;
        lblNetTotalValue.Text = "0.00";
        lblNetTotalValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(238, 49);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(65, 24);
        lblStatus.TabIndex = 0;
        lblStatus.Text = "الحالة";
        // 
        // lblStatusValue
        // 
        lblStatusValue.BackColor = Color.White;
        lblStatusValue.BorderStyle = BorderStyle.FixedSingle;
        lblStatusValue.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblStatusValue.ForeColor = Color.FromArgb(14, 82, 52);
        lblStatusValue.Location = new Point(185, 75);
        lblStatusValue.Name = "lblStatusValue";
        lblStatusValue.Size = new Size(170, 32);
        lblStatusValue.TabIndex = 0;
        lblStatusValue.Text = "—";
        lblStatusValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblNotes
        // 
        lblNotes.Location = new Point(1119, 125);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(177, 26);
        lblNotes.TabIndex = 0;
        lblNotes.Text = "البيان / ملاحظات";
        lblNotes.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblNotesReq
        // 
        lblNotesReq.AutoSize = true;
        lblNotesReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblNotesReq.ForeColor = Color.Red;
        lblNotesReq.Location = new Point(1101, 125);
        lblNotesReq.Name = "lblNotesReq";
        lblNotesReq.Size = new Size(23, 24);
        lblNotesReq.TabIndex = 0;
        lblNotesReq.Text = "*";
        // 
        // txtNotes
        // 
        txtNotes.BackColor = Color.White;
        txtNotes.Font = new Font("Tahoma", 10F);
        txtNotes.Location = new Point(185, 123);
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.RightToLeft = RightToLeft.Yes;
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.Size = new Size(915, 60);
        txtNotes.TabIndex = 3;
        txtNotes.TextChanged += txtNotes_TextChanged;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 260);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1432, 83);
        gbToolbar.TabIndex = 2;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnNew);
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnEdit);
        flpToolbar.Controls.Add(btnDelete);
        flpToolbar.Controls.Add(btnPost);
        flpToolbar.Controls.Add(btnCancelDocument);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1420, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnNew
        // 
        btnNew.AutoSize = true;
        btnNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNew.BackColor = Color.FromArgb(13, 110, 253);
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(1283, 3);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.Size = new Size(122, 35);
        btnNew.TabIndex = 0;
        btnNew.Text = "🆕 جديد";
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.FromArgb(25, 135, 84);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(1159, 3);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(118, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "💾 حفظ";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnEdit
        // 
        btnEdit.AutoSize = true;
        btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnEdit.BackColor = Color.FromArgb(255, 193, 7);
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnEdit.ForeColor = Color.FromArgb(30, 41, 59);
        btnEdit.Location = new Point(1023, 3);
        btnEdit.MaximumSize = new Size(0, 35);
        btnEdit.MinimumSize = new Size(0, 35);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new Padding(12, 0, 12, 0);
        btnEdit.Size = new Size(130, 35);
        btnEdit.TabIndex = 2;
        btnEdit.Text = "✏️ تعديل";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.AutoSize = true;
        btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDelete.BackColor = Color.FromArgb(220, 53, 69);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(894, 3);
        btnDelete.MaximumSize = new Size(0, 35);
        btnDelete.MinimumSize = new Size(0, 35);
        btnDelete.Name = "btnDelete";
        btnDelete.Padding = new Padding(12, 0, 12, 0);
        btnDelete.Size = new Size(123, 35);
        btnDelete.TabIndex = 3;
        btnDelete.Text = "🗑 حذف";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnPost
        // 
        btnPost.AutoSize = true;
        btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPost.BackColor = Color.FromArgb(23, 162, 184);
        btnPost.FlatStyle = FlatStyle.Flat;
        btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPost.ForeColor = Color.White;
        btnPost.Location = new Point(756, 3);
        btnPost.MaximumSize = new Size(0, 35);
        btnPost.MinimumSize = new Size(0, 35);
        btnPost.Name = "btnPost";
        btnPost.Padding = new Padding(12, 0, 12, 0);
        btnPost.Size = new Size(132, 35);
        btnPost.TabIndex = 4;
        btnPost.Text = "📤 ترحيل";
        btnPost.UseVisualStyleBackColor = false;
        btnPost.Click += btnPost_Click;
        // 
        // btnCancelDocument
        // 
        btnCancelDocument.AutoSize = true;
        btnCancelDocument.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCancelDocument.BackColor = Color.FromArgb(220, 53, 69);
        btnCancelDocument.FlatStyle = FlatStyle.Flat;
        btnCancelDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnCancelDocument.ForeColor = Color.White;
        btnCancelDocument.Location = new Point(551, 3);
        btnCancelDocument.MaximumSize = new Size(0, 35);
        btnCancelDocument.MinimumSize = new Size(0, 35);
        btnCancelDocument.Name = "btnCancelDocument";
        btnCancelDocument.Padding = new Padding(12, 0, 12, 0);
        btnCancelDocument.Size = new Size(199, 35);
        btnCancelDocument.TabIndex = 5;
        btnCancelDocument.Text = "🚫 إلغاء المستند";
        btnCancelDocument.UseVisualStyleBackColor = false;
        btnCancelDocument.Click += btnCancelDocument_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(407, 3);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "🔄 تحديث";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(248, 249, 250);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.FromArgb(30, 41, 59);
        btnClose.Location = new Point(279, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(122, 35);
        btnClose.TabIndex = 7;
        btnClose.TabStop = false;
        btnClose.Text = "🚪 خروج";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 343);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1432, 112);
        pnlFilters.TabIndex = 3;
        // 
        // gbFilter
        // 
        gbFilter.Controls.Add(lblFilterBy);
        gbFilter.Controls.Add(cbFilterBy);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(lblStatusFilter);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(chkOnlyCancelled);
        gbFilter.Controls.Add(lblFrom);
        gbFilter.Controls.Add(dtpFrom);
        gbFilter.Controls.Add(lblTo);
        gbFilter.Controls.Add(dtpTo);
        gbFilter.Controls.Add(btnRangeToday);
        gbFilter.Controls.Add(btnRangeMonth);
        gbFilter.Controls.Add(btnRange30);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 9F);
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(1280, 104);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblFilterBy.ForeColor = Color.FromArgb(33, 37, 41);
        lblFilterBy.Location = new Point(1196, 30);
        lblFilterBy.Name = "lblFilterBy";
        lblFilterBy.Size = new Size(86, 22);
        lblFilterBy.TabIndex = 0;
        lblFilterBy.Text = "تصفية بـ:";
        // 
        // cbFilterBy
        // 
        cbFilterBy.BackColor = Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.FlatStyle = FlatStyle.Flat;
        cbFilterBy.Font = new Font("Tahoma", 9F);
        cbFilterBy.Items.AddRange(new object[] { "لا شيء", "رقم السند", "البيان", "الصندوق", "المبلغ" });
        cbFilterBy.Location = new Point(1040, 28);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.Size = new Size(150, 30);
        cbFilterBy.TabIndex = 1;
        cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.Font = new Font("Tahoma", 9F);
        txtFilterValue.Location = new Point(707, 28);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "اكتب قيمة التصفية...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(323, 29);
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        txtFilterValue.KeyDown += txtFilterValue_KeyDown;
        // 
        // lblStatusFilter
        // 
        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblStatusFilter.ForeColor = Color.FromArgb(33, 37, 41);
        lblStatusFilter.Location = new Point(1198, 64);
        lblStatusFilter.Name = "lblStatusFilter";
        lblStatusFilter.Size = new Size(67, 22);
        lblStatusFilter.TabIndex = 0;
        lblStatusFilter.Text = "الحالة:";
        // 
        // cbStatus
        // 
        cbStatus.BackColor = Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.FlatStyle = FlatStyle.Flat;
        cbStatus.Font = new Font("Tahoma", 9F);
        cbStatus.Location = new Point(1040, 62);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(150, 30);
        cbStatus.TabIndex = 3;
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
        // 
        // chkOnlyCancelled
        // 
        chkOnlyCancelled.AutoSize = true;
        chkOnlyCancelled.FlatStyle = FlatStyle.Flat;
        chkOnlyCancelled.Font = new Font("Tahoma", 9F);
        chkOnlyCancelled.ForeColor = Color.FromArgb(33, 37, 41);
        chkOnlyCancelled.Location = new Point(916, 67);
        chkOnlyCancelled.Name = "chkOnlyCancelled";
        chkOnlyCancelled.Size = new Size(114, 26);
        chkOnlyCancelled.TabIndex = 4;
        chkOnlyCancelled.Text = "الملغاة فقط";
        chkOnlyCancelled.CheckedChanged += chkOnlyCancelled_CheckedChanged;
        // 
        // lblFrom
        // 
        lblFrom.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblFrom.ForeColor = Color.FromArgb(33, 37, 41);
        lblFrom.Location = new Point(602, 30);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(48, 26);
        lblFrom.TabIndex = 0;
        lblFrom.Text = "من:";
        lblFrom.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = Color.White;
        dtpFrom.Font = new Font("Tahoma", 9F);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(471, 29);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(128, 29);
        dtpFrom.TabIndex = 5;
        dtpFrom.ValueChanged += dtpFrom_ValueChanged;
        // 
        // lblTo
        // 
        lblTo.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblTo.ForeColor = Color.FromArgb(33, 37, 41);
        lblTo.Location = new Point(420, 30);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(48, 26);
        lblTo.TabIndex = 0;
        lblTo.Text = "إلى:";
        lblTo.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpTo
        // 
        dtpTo.BackColor = Color.White;
        dtpTo.Font = new Font("Tahoma", 9F);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(289, 29);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(128, 29);
        dtpTo.TabIndex = 6;
        dtpTo.ValueChanged += dtpTo_ValueChanged;
        // 
        // btnClearFilters
        // 
        btnClearFilters.AutoSize = true;
        btnClearFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClearFilters.BackColor = Color.FromArgb(108, 117, 125);
        btnClearFilters.Cursor = Cursors.Hand;
        btnClearFilters.Enabled = false;
        btnClearFilters.FlatAppearance.BorderSize = 0;
        btnClearFilters.FlatStyle = FlatStyle.Flat;
        btnClearFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClearFilters.ForeColor = Color.White;
        btnClearFilters.Location = new Point(11, 33);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 10;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        btnClearFilters.UseVisualStyleBackColor = false;
        btnClearFilters.Click += btnClearFilters_Click;
        // 
        // btnToggleFilters
        // 
        btnToggleFilters.BackColor = Color.FromArgb(248, 249, 250);
        btnToggleFilters.Cursor = Cursors.Hand;
        btnToggleFilters.Dock = DockStyle.Left;
        btnToggleFilters.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnToggleFilters.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnToggleFilters.FlatStyle = FlatStyle.Popup;
        btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnToggleFilters.ForeColor = Color.FromArgb(14, 82, 52);
        btnToggleFilters.Location = new Point(6, 4);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
        btnToggleFilters.Size = new Size(140, 104);
        btnToggleFilters.TabIndex = 11;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // pnlGrid
        // 
        pnlGrid.Controls.Add(dgvMain);
        pnlGrid.Controls.Add(lblEmpty);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 455);
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(0, 10, 0, 0);
        pnlGrid.Size = new Size(1432, 316);
        pnlGrid.TabIndex = 4;
        // 
        // dgvMain
        // 
        dgvMain.AllowUserToAddRows = false;
        dgvMain.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMain.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvMain.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMain.Columns.AddRange(new DataGridViewColumn[] { colId, colExpenseNo, colExpenseDate, colCashBoxName, colAmount, colNotes, colStatusName });
        dgvMain.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = Color.White;
        dataGridViewCellStyle9.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle9.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
        dgvMain.DefaultCellStyle = dataGridViewCellStyle9;
        dgvMain.Dock = DockStyle.Fill;
        dgvMain.EnableHeadersVisualStyles = false;
        dgvMain.GridColor = Color.FromArgb(205, 225, 205);
        dgvMain.Location = new Point(0, 10);
        dgvMain.MultiSelect = false;
        dgvMain.Name = "dgvMain";
        dgvMain.ReadOnly = true;
        dgvMain.RowHeadersVisible = false;
        dgvMain.RowHeadersWidth = 62;
        dgvMain.RowTemplate.Height = 32;
        dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMain.Size = new Size(1432, 306);
        dgvMain.TabIndex = 0;
        dgvMain.CellClick += dgvMain_CellClick;
        dgvMain.DoubleClick += dgvMain_DoubleClick;
        // 
        // colId
        // 
        colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colId.DataPropertyName = "Id";
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colId.DefaultCellStyle = dataGridViewCellStyle4;
        colId.FillWeight = 5F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 60;
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colExpenseNo
        // 
        colExpenseNo.DataPropertyName = "ExpenseNo";
        colExpenseNo.HeaderText = "رقم المصروف";
        colExpenseNo.MinimumWidth = 8;
        colExpenseNo.Name = "colExpenseNo";
        colExpenseNo.ReadOnly = true;
        // 
        // colExpenseDate
        // 
        colExpenseDate.DataPropertyName = "ExpenseDate";
        colExpenseDate.HeaderText = "التاريخ";
        colExpenseDate.MinimumWidth = 8;
        colExpenseDate.Name = "colExpenseDate";
        colExpenseDate.ReadOnly = true;
        // 
        // colCashBoxName
        // 
        colCashBoxName.DataPropertyName = "CashBoxName";
        colCashBoxName.HeaderText = "الصندوق";
        colCashBoxName.MinimumWidth = 8;
        colCashBoxName.Name = "colCashBoxName";
        colCashBoxName.ReadOnly = true;
        // 
        // colAmount
        // 
        colAmount.DataPropertyName = "Amount";
        colAmount.HeaderText = "المبلغ";
        colAmount.MinimumWidth = 8;
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        // 
        // colNotes
        // 
        colNotes.DataPropertyName = "Notes";
        colNotes.HeaderText = "ملاحظات";
        colNotes.MinimumWidth = 8;
        colNotes.Name = "colNotes";
        colNotes.ReadOnly = true;
        // 
        // colStatusName
        // 
        colStatusName.DataPropertyName = "StatusName";
        colStatusName.HeaderText = "الحالة";
        colStatusName.MinimumWidth = 8;
        colStatusName.Name = "colStatusName";
        colStatusName.ReadOnly = true;
        // 
        // lblEmpty
        // 
        lblEmpty.BackColor = Color.Transparent;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblEmpty.ForeColor = Color.FromArgb(33, 37, 41);
        lblEmpty.Location = new Point(0, 10);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(1432, 306);
        lblEmpty.TabIndex = 1;
        lblEmpty.Text = "لا توجد بيانات للعرض";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        // 
        // pnlSummary
        // 
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 771);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1432, 32);
        pnlSummary.TabIndex = 5;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1432, 32);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المعروض: 0 من 0 — الإجمالي: 0.00";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // toolTip
        // 
        toolTip.AutomaticDelay = 300;
        toolTip.BackColor = Color.White;
        toolTip.ForeColor = Color.Black;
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
        tlpRoot.Size = new Size(1432, 803);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlFields);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1432, 803);
        pnlContent.TabIndex = 0;
        // 
        // btnRange30
        // 
        btnRange30.AutoSize = true;
        btnRange30.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRange30.BackColor = Color.FromArgb(248, 249, 250);
        btnRange30.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRange30.FlatStyle = FlatStyle.Flat;
        btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRange30.ForeColor = Color.FromArgb(30, 41, 59);
        btnRange30.Location = new Point(234, 64);
        btnRange30.MaximumSize = new Size(0, 35);
        btnRange30.MinimumSize = new Size(0, 35);
        btnRange30.Name = "btnRange30";
        btnRange30.Padding = new Padding(12, 0, 12, 0);
        btnRange30.Size = new Size(181, 35);
        btnRange30.TabIndex = 9;
        btnRange30.Text = "📆 آخر 30 يوماً";
        btnRange30.UseVisualStyleBackColor = false;
        btnRange30.Click += btnRange30_Click;
        // 
        // btnRangeMonth
        // 
        btnRangeMonth.AutoSize = true;
        btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeMonth.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeMonth.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeMonth.FlatStyle = FlatStyle.Flat;
        btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeMonth.ForeColor = Color.FromArgb(30, 41, 59);
        btnRangeMonth.Location = new Point(415, 64);
        btnRangeMonth.MaximumSize = new Size(0, 35);
        btnRangeMonth.MinimumSize = new Size(0, 35);
        btnRangeMonth.Name = "btnRangeMonth";
        btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
        btnRangeMonth.Size = new Size(172, 35);
        btnRangeMonth.TabIndex = 8;
        btnRangeMonth.Text = "🗓️ هذا الشهر";
        btnRangeMonth.UseVisualStyleBackColor = false;
        btnRangeMonth.Click += btnRangeMonth_Click;
        // 
        // btnRangeToday
        // 
        btnRangeToday.AutoSize = true;
        btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeToday.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeToday.FlatStyle = FlatStyle.Flat;
        btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeToday.ForeColor = Color.FromArgb(30, 41, 59);
        btnRangeToday.Location = new Point(587, 64);
        btnRangeToday.MaximumSize = new Size(0, 35);
        btnRangeToday.MinimumSize = new Size(0, 35);
        btnRangeToday.Name = "btnRangeToday";
        btnRangeToday.Padding = new Padding(12, 0, 12, 0);
        btnRangeToday.Size = new Size(121, 35);
        btnRangeToday.TabIndex = 7;
        btnRangeToday.Text = "📅 اليوم";
        btnRangeToday.UseVisualStyleBackColor = false;
        btnRangeToday.Click += btnRangeToday_Click;
        // 
        // frmCRUDCExpensesMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1432, 803);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MinimumSize = new Size(1432, 803);
        Name = "frmCRUDCExpensesMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "إدارة المصروفات";
        Load += frmExpensesMaster_Load;
        cmsRows.ResumeLayout(false);
        pnlFields.ResumeLayout(false);
        gbDocument.ResumeLayout(false);
        gbDocument.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMain).EndInit();
        pnlSummary.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.GroupBox gbDocument;
    private System.Windows.Forms.Label lblExpenseNo;
    private System.Windows.Forms.TextBox txtExpenseNo;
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
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblStatusValue;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.Label lblNotesReq;
    private System.Windows.Forms.TextBox txtNotes;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnPost;
    private System.Windows.Forms.Button btnCancelDocument;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.GroupBox gbFilter;
    private System.Windows.Forms.Label lblFilterBy;
    private System.Windows.Forms.ComboBox cbFilterBy;
    private System.Windows.Forms.TextBox txtFilterValue;
    private System.Windows.Forms.Label lblStatusFilter;
    private System.Windows.Forms.ComboBox cbStatus;
    private System.Windows.Forms.CheckBox chkOnlyCancelled;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.DateTimePicker dtpFrom;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.DataGridView dgvMain;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colExpenseNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colExpenseDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCashBoxName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatusName;
    private System.Windows.Forms.Label lblEmpty;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.ContextMenuStrip cmsRows;
    private System.Windows.Forms.ToolStripMenuItem cmsView;
    private System.Windows.Forms.ToolStripMenuItem cmsPost;
    private System.Windows.Forms.ToolStripMenuItem cmsCancel;
    private System.Windows.Forms.ToolStripMenuItem cmsDelete;
    private System.Windows.Forms.ToolStripSeparator cmsSeparator;
    private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.ToolTip liveTip;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
    private Button btnRangeToday;
    private Button btnRangeMonth;
    private Button btnRange30;
}
