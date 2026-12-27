namespace SalesSystem.Desktop.Screens.CustomerReceipts.Forms;

partial class frmCRUDCustomerReceiptsMaster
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlGrid = new Panel();
        lblEmptyState = new Label();
        dgvMain = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colReceiptNo = new DataGridViewTextBoxColumn();
        colDate = new DataGridViewTextBoxColumn();
        colCustomer = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colPaymentMethod = new DataGridViewTextBoxColumn();
        colCashBox = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colNotes = new DataGridViewTextBoxColumn();
        cmsRows = new ContextMenuStrip(components);
        cmsEdit = new ToolStripMenuItem();
        cmsPost = new ToolStripMenuItem();
        cmsCancelDocument = new ToolStripMenuItem();
        cmsSeparator = new ToolStripSeparator();
        cmsRefresh = new ToolStripMenuItem();
        pnlSummary = new Panel();
        lblSummary = new Label();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblFilterBy = new Label();
        cbFilterBy = new ComboBox();
        txtFilterValue = new TextBox();
        lblStatus = new Label();
        cbStatus = new ComboBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        btnRangeToday = new Button();
        btnRangeMonth = new Button();
        btnRange30 = new Button();
        chkOnlyUnapplied = new CheckBox();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnPost = new Button();
        btnCancelDocument = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFields = new Panel();
        gbDocument = new GroupBox();
        lblReceiptNo = new Label();
        txtReceiptNo = new TextBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblCustomer = new Label();
        lblCustomerReq = new Label();
        tlpCustomerPicker = new TableLayoutPanel();
        txtCustomerId = new TextBox();
        txtSelectedCustomer = new TextBox();
        btnPickCustomer = new Button();
        lblCashBox = new Label();
        lblCashBoxReq = new Label();
        cmbCashBox = new ComboBox();
        chkDefaultCashBox = new CheckBox();
        gbAmount = new GroupBox();
        lblAmount = new Label();
        lblAmountReq = new Label();
        numAmount = new NumericUpDown();
        lblAmountValue = new Label();
        lblPaymentMethod = new Label();
        cmbPaymentMethod = new ComboBox();
        lblNotes = new Label();
        txtNotes = new TextBox();
        gbAllocations = new GroupBox();
        lblInvoice = new Label();
        cmbInvoice = new ComboBox();
        lblAllocationAmount = new Label();
        numAllocationAmount = new NumericUpDown();
        btnAddAllocation = new Button();
        lblAllocationSummary = new Label();
        dgvAllocations = new DataGridView();
        colAllocId = new DataGridViewTextBoxColumn();
        colAllocInvoiceNo = new DataGridViewTextBoxColumn();
        colAllocAmount = new DataGridViewTextBoxColumn();
        lblMode = new Label();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        liveTip = new ToolTip(components);
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMain).BeginInit();
        cmsRows.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFields.SuspendLayout();
        gbDocument.SuspendLayout();
        tlpCustomerPicker.SuspendLayout();
        gbAmount.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        gbAllocations.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAllocationAmount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvAllocations).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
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
        tlpRoot.Size = new Size(1432, 800);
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
        pnlContent.Size = new Size(1432, 800);
        pnlContent.TabIndex = 0;
        // 
        // pnlGrid
        // 
        pnlGrid.Controls.Add(lblEmptyState);
        pnlGrid.Controls.Add(dgvMain);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 560);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(0, 10, 0, 0);
        pnlGrid.Size = new Size(1432, 208);
        pnlGrid.TabIndex = 4;
        // 
        // lblEmptyState
        // 
        lblEmptyState.BackColor = Color.FromArgb(220, 240, 220);
        lblEmptyState.Dock = DockStyle.Fill;
        lblEmptyState.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblEmptyState.ForeColor = Color.FromArgb(33, 37, 41);
        lblEmptyState.Location = new Point(0, 10);
        lblEmptyState.Name = "lblEmptyState";
        lblEmptyState.Size = new Size(1432, 198);
        lblEmptyState.TabIndex = 1;
        lblEmptyState.Text = "لا توجد سندات قبض مطابقة للمعايير الحالية";
        lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyState.Visible = false;
        // 
        // dgvMain
        // 
        dgvMain.AllowUserToAddRows = false;
        dgvMain.AllowUserToDeleteRows = false;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(245, 252, 245);
        dgvMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMain.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvMain.BorderStyle = BorderStyle.None;
        dgvMain.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle6.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        dataGridViewCellStyle6.ForeColor = Color.White;
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle6.SelectionForeColor = Color.White;
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        dgvMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
        dgvMain.ColumnHeadersHeight = 45;
        dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvMain.Columns.AddRange(new DataGridViewColumn[] { colId, colReceiptNo, colDate, colCustomer, colAmount, colPaymentMethod, colCashBox, colStatus, colNotes });
        dgvMain.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle8.BackColor = Color.White;
        dataGridViewCellStyle8.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle8.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
        dgvMain.DefaultCellStyle = dataGridViewCellStyle8;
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
        dgvMain.Size = new Size(1432, 198);
        dgvMain.TabIndex = 0;
        dgvMain.CellClick += dgvMain_CellClick;
        dgvMain.CellDoubleClick += dgvMain_CellDoubleClick;
        // 
        // colId
        // 
        colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colId.DataPropertyName = "Id";
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colId.DefaultCellStyle = dataGridViewCellStyle7;
        colId.FillWeight = 5F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 60;
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colReceiptNo
        // 
        colReceiptNo.DataPropertyName = "ReceiptNo";
        colReceiptNo.HeaderText = "رقم السند";
        colReceiptNo.MinimumWidth = 8;
        colReceiptNo.Name = "colReceiptNo";
        colReceiptNo.ReadOnly = true;
        // 
        // colDate
        // 
        colDate.DataPropertyName = "ReceiptDate";
        colDate.HeaderText = "التاريخ";
        colDate.MinimumWidth = 8;
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        // 
        // colCustomer
        // 
        colCustomer.DataPropertyName = "CustomerName";
        colCustomer.HeaderText = "العميل";
        colCustomer.MinimumWidth = 8;
        colCustomer.Name = "colCustomer";
        colCustomer.ReadOnly = true;
        // 
        // colAmount
        // 
        colAmount.DataPropertyName = "Amount";
        colAmount.HeaderText = "المبلغ";
        colAmount.MinimumWidth = 8;
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        // 
        // colPaymentMethod
        // 
        colPaymentMethod.DataPropertyName = "PaymentMethodName";
        colPaymentMethod.HeaderText = "طريقة الدفع";
        colPaymentMethod.MinimumWidth = 8;
        colPaymentMethod.Name = "colPaymentMethod";
        colPaymentMethod.ReadOnly = true;
        // 
        // colCashBox
        // 
        colCashBox.DataPropertyName = "CashBoxName";
        colCashBox.HeaderText = "الصندوق";
        colCashBox.MinimumWidth = 8;
        colCashBox.Name = "colCashBox";
        colCashBox.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "StatusName";
        colStatus.HeaderText = "الحالة";
        colStatus.MinimumWidth = 8;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // colNotes
        // 
        colNotes.DataPropertyName = "Notes";
        colNotes.HeaderText = "ملاحظات";
        colNotes.MinimumWidth = 8;
        colNotes.Name = "colNotes";
        colNotes.ReadOnly = true;
        // 
        // cmsRows
        // 
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { cmsEdit, cmsPost, cmsCancelDocument, cmsSeparator, cmsRefresh });
        cmsRows.Name = "cmsRows";
        cmsRows.Size = new Size(214, 138);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // cmsEdit
        // 
        cmsEdit.Name = "cmsEdit";
        cmsEdit.Size = new Size(213, 32);
        cmsEdit.Text = "✏️ عرض / تحرير";
        cmsEdit.Click += cmsEdit_Click;
        // 
        // cmsPost
        // 
        cmsPost.Name = "cmsPost";
        cmsPost.Size = new Size(213, 32);
        cmsPost.Text = "📤 ترحيل";
        cmsPost.Click += cmsPost_Click;
        // 
        // cmsCancelDocument
        // 
        cmsCancelDocument.Name = "cmsCancelDocument";
        cmsCancelDocument.Size = new Size(213, 32);
        cmsCancelDocument.Text = "🚫 إلغاء المستند";
        cmsCancelDocument.Click += cmsCancelDocument_Click;
        // 
        // cmsSeparator
        // 
        cmsSeparator.Name = "cmsSeparator";
        cmsSeparator.Size = new Size(210, 6);
        // 
        // cmsRefresh
        // 
        cmsRefresh.Name = "cmsRefresh";
        cmsRefresh.Size = new Size(213, 32);
        cmsRefresh.Text = "🔄 تحديث (F5)";
        cmsRefresh.Click += cmsRefresh_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 768);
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
        lblSummary.Text = "المعروض: 0 من 0";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFilters
        // 
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 448);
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
        gbFilter.Controls.Add(lblStatus);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(lblFrom);
        gbFilter.Controls.Add(dtpFrom);
        gbFilter.Controls.Add(lblTo);
        gbFilter.Controls.Add(dtpTo);
        gbFilter.Controls.Add(btnRangeToday);
        gbFilter.Controls.Add(btnRangeMonth);
        gbFilter.Controls.Add(btnRange30);
        gbFilter.Controls.Add(chkOnlyUnapplied);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(10);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(1280, 104);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Location = new Point(1130, 25);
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
        cbFilterBy.Items.AddRange(new object[] { "العميل", "رقم السند", "البيان", "المبلغ" });
        cbFilterBy.Location = new Point(975, 22);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.Size = new Size(145, 30);
        cbFilterBy.TabIndex = 1;
        cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.Font = new Font("Tahoma", 9F);
        txtFilterValue.Location = new Point(694, 22);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "اكتب قيمة التصفية...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(271, 29);
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(1130, 65);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(67, 22);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "الحالة:";
        // 
        // cbStatus
        // 
        cbStatus.BackColor = Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.FlatStyle = FlatStyle.Flat;
        cbStatus.Font = new Font("Tahoma", 9F);
        cbStatus.Location = new Point(975, 61);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(145, 30);
        cbStatus.TabIndex = 4;
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
        // 
        // lblFrom
        // 
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(608, 27);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(43, 22);
        lblFrom.TabIndex = 5;
        lblFrom.Text = "من:";
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = Color.White;
        dtpFrom.Font = new Font("Tahoma", 9F);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(472, 24);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.RightToLeft = RightToLeft.Yes;
        dtpFrom.Size = new Size(130, 29);
        dtpFrom.TabIndex = 6;
        dtpFrom.ValueChanged += dtpFrom_ValueChanged;
        // 
        // lblTo
        // 
        lblTo.AutoSize = true;
        lblTo.Location = new Point(411, 27);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(49, 22);
        lblTo.TabIndex = 7;
        lblTo.Text = "إلى:";
        // 
        // dtpTo
        // 
        dtpTo.BackColor = Color.White;
        dtpTo.Font = new Font("Tahoma", 9F);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(275, 24);
        dtpTo.Name = "dtpTo";
        dtpTo.RightToLeft = RightToLeft.Yes;
        dtpTo.Size = new Size(130, 29);
        dtpTo.TabIndex = 8;
        dtpTo.ValueChanged += dtpTo_ValueChanged;
        // 
        // btnRangeToday
        // 
        btnRangeToday.AutoSize = true;
        btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeToday.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeToday.FlatStyle = FlatStyle.Flat;
        btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeToday.ForeColor = Color.FromArgb(14, 82, 52);
        btnRangeToday.Location = new Point(573, 56);
        btnRangeToday.MaximumSize = new Size(0, 35);
        btnRangeToday.MinimumSize = new Size(0, 35);
        btnRangeToday.Name = "btnRangeToday";
        btnRangeToday.Padding = new Padding(12, 0, 12, 0);
        btnRangeToday.Size = new Size(121, 35);
        btnRangeToday.TabIndex = 9;
        btnRangeToday.Text = "📅 اليوم";
        toolTip.SetToolTip(btnRangeToday, "سندات اليوم فقط");
        btnRangeToday.UseVisualStyleBackColor = false;
        btnRangeToday.Click += btnRangeToday_Click;
        // 
        // btnRangeMonth
        // 
        btnRangeMonth.AutoSize = true;
        btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeMonth.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeMonth.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeMonth.FlatStyle = FlatStyle.Flat;
        btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeMonth.ForeColor = Color.FromArgb(14, 82, 52);
        btnRangeMonth.Location = new Point(401, 56);
        btnRangeMonth.MaximumSize = new Size(0, 35);
        btnRangeMonth.MinimumSize = new Size(0, 35);
        btnRangeMonth.Name = "btnRangeMonth";
        btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
        btnRangeMonth.Size = new Size(172, 35);
        btnRangeMonth.TabIndex = 10;
        btnRangeMonth.Text = "🗓️ هذا الشهر";
        toolTip.SetToolTip(btnRangeMonth, "من بداية الشهر الحالي حتى اليوم");
        btnRangeMonth.UseVisualStyleBackColor = false;
        btnRangeMonth.Click += btnRangeMonth_Click;
        // 
        // btnRange30
        // 
        btnRange30.AutoSize = true;
        btnRange30.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRange30.BackColor = Color.FromArgb(248, 249, 250);
        btnRange30.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRange30.FlatStyle = FlatStyle.Flat;
        btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRange30.ForeColor = Color.FromArgb(14, 82, 52);
        btnRange30.Location = new Point(220, 56);
        btnRange30.MaximumSize = new Size(0, 35);
        btnRange30.MinimumSize = new Size(0, 35);
        btnRange30.Name = "btnRange30";
        btnRange30.Padding = new Padding(12, 0, 12, 0);
        btnRange30.Size = new Size(181, 35);
        btnRange30.TabIndex = 11;
        btnRange30.Text = "📆 آخر 30 يوماً";
        toolTip.SetToolTip(btnRange30, "آخر 30 يوماً");
        btnRange30.UseVisualStyleBackColor = false;
        btnRange30.Click += btnRange30_Click;
        // 
        // chkOnlyUnapplied
        // 
        chkOnlyUnapplied.AutoSize = true;
        chkOnlyUnapplied.FlatStyle = FlatStyle.Flat;
        chkOnlyUnapplied.Font = new Font("Tahoma", 9F);
        chkOnlyUnapplied.Location = new Point(802, 63);
        chkOnlyUnapplied.Name = "chkOnlyUnapplied";
        chkOnlyUnapplied.Size = new Size(167, 26);
        chkOnlyUnapplied.TabIndex = 12;
        chkOnlyUnapplied.Text = "غير المخصصة فقط";
        toolTip.SetToolTip(chkOnlyUnapplied, "السندات التي لم يُخصَّص كامل مبلغها بعد");
        chkOnlyUnapplied.UseVisualStyleBackColor = false;
        chkOnlyUnapplied.CheckedChanged += chkOnlyUnapplied_CheckedChanged;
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
        btnClearFilters.Location = new Point(6, 35);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 13;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح كل أدوات التصفية (Esc) — لا يعيد تحميل البيانات");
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
        btnToggleFilters.TabIndex = 14;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 365);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1432, 83);
        gbToolbar.TabIndex = 2;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.AutoSize = true;
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnNew);
        flpToolbar.Controls.Add(btnSave);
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
        btnNew.Location = new Point(1280, 7);
        btnNew.Margin = new Padding(6, 7, 6, 0);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.Size = new Size(122, 35);
        btnNew.TabIndex = 0;
        btnNew.Text = "🆕 جديد";
        toolTip.SetToolTip(btnNew, "سند قبض جديد (F2)");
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
        btnSave.Location = new Point(1150, 7);
        btnSave.Margin = new Padding(6, 7, 6, 0);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(118, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "💾 حفظ";
        toolTip.SetToolTip(btnSave, "حفظ سند القبض (وضع الإضافة أو التعديل)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnPost
        // 
        btnPost.AutoSize = true;
        btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPost.BackColor = Color.FromArgb(23, 162, 184);
        btnPost.Enabled = false;
        btnPost.FlatStyle = FlatStyle.Flat;
        btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPost.ForeColor = Color.White;
        btnPost.Location = new Point(1006, 7);
        btnPost.Margin = new Padding(6, 7, 6, 0);
        btnPost.MaximumSize = new Size(0, 35);
        btnPost.MinimumSize = new Size(0, 35);
        btnPost.Name = "btnPost";
        btnPost.Padding = new Padding(12, 0, 12, 0);
        btnPost.Size = new Size(132, 35);
        btnPost.TabIndex = 2;
        btnPost.Text = "📤 ترحيل";
        toolTip.SetToolTip(btnPost, "ترحيل السند المسودة (F4) — لا يمكن ترحيل غير المسودة");
        btnPost.UseVisualStyleBackColor = false;
        btnPost.Click += btnPost_Click;
        // 
        // btnCancelDocument
        // 
        btnCancelDocument.AutoSize = true;
        btnCancelDocument.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCancelDocument.BackColor = Color.FromArgb(220, 53, 69);
        btnCancelDocument.Enabled = false;
        btnCancelDocument.FlatStyle = FlatStyle.Flat;
        btnCancelDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnCancelDocument.ForeColor = Color.White;
        btnCancelDocument.Location = new Point(795, 7);
        btnCancelDocument.Margin = new Padding(6, 7, 6, 0);
        btnCancelDocument.MaximumSize = new Size(0, 35);
        btnCancelDocument.MinimumSize = new Size(0, 35);
        btnCancelDocument.Name = "btnCancelDocument";
        btnCancelDocument.Padding = new Padding(12, 0, 12, 0);
        btnCancelDocument.Size = new Size(199, 35);
        btnCancelDocument.TabIndex = 3;
        btnCancelDocument.Text = "🚫 إلغاء المستند";
        toolTip.SetToolTip(btnCancelDocument, "إلغاء المستند (Delete) — بديل الحذف، لا حذف على سند قبض");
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
        btnRefresh.Location = new Point(645, 7);
        btnRefresh.Margin = new Padding(6, 7, 6, 0);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 4;
        btnRefresh.Text = "🔄 تحديث";
        toolTip.SetToolTip(btnRefresh, "تحديث كل بيانات الشاشة (F5)");
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(511, 7);
        btnClose.Margin = new Padding(6, 7, 6, 0);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(122, 35);
        btnClose.TabIndex = 5;
        btnClose.TabStop = false;
        btnClose.Text = "🚪 خروج";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFields
        // 
        pnlFields.Controls.Add(gbDocument);
        pnlFields.Controls.Add(gbAmount);
        pnlFields.Controls.Add(gbAllocations);
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 50);
        pnlFields.Name = "pnlFields";
        pnlFields.Size = new Size(1432, 315);
        pnlFields.TabIndex = 1;
        // 
        // gbDocument
        // 
        gbDocument.BackColor = Color.FromArgb(170, 220, 170);
        gbDocument.Controls.Add(lblReceiptNo);
        gbDocument.Controls.Add(txtReceiptNo);
        gbDocument.Controls.Add(lblDate);
        gbDocument.Controls.Add(dtpDate);
        gbDocument.Controls.Add(lblCustomer);
        gbDocument.Controls.Add(lblCustomerReq);
        gbDocument.Controls.Add(tlpCustomerPicker);
        gbDocument.Controls.Add(lblCashBox);
        gbDocument.Controls.Add(lblCashBoxReq);
        gbDocument.Controls.Add(cmbCashBox);
        gbDocument.Controls.Add(chkDefaultCashBox);
        gbDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbDocument.ForeColor = Color.FromArgb(14, 82, 52);
        gbDocument.Location = new Point(720, 3);
        gbDocument.Name = "gbDocument";
        gbDocument.Size = new Size(700, 165);
        gbDocument.TabIndex = 0;
        gbDocument.TabStop = false;
        gbDocument.Text = "بيانات السند";
        // 
        // lblReceiptNo
        // 
        lblReceiptNo.AutoSize = true;
        lblReceiptNo.Location = new Point(451, 14);
        lblReceiptNo.Name = "lblReceiptNo";
        lblReceiptNo.Size = new Size(114, 24);
        lblReceiptNo.TabIndex = 0;
        lblReceiptNo.Text = "رقم السند:";
        // 
        // txtReceiptNo
        // 
        txtReceiptNo.BackColor = Color.White;
        txtReceiptNo.Location = new Point(370, 41);
        txtReceiptNo.Name = "txtReceiptNo";
        txtReceiptNo.ReadOnly = true;
        txtReceiptNo.Size = new Size(310, 32);
        txtReceiptNo.TabIndex = 0;
        txtReceiptNo.TabStop = false;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(147, 14);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(77, 24);
        lblDate.TabIndex = 1;
        lblDate.Text = "التاريخ:";
        // 
        // dtpDate
        // 
        dtpDate.BackColor = Color.White;
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(20, 41);
        dtpDate.Name = "dtpDate";
        dtpDate.RightToLeft = RightToLeft.Yes;
        dtpDate.Size = new Size(330, 32);
        dtpDate.TabIndex = 1;
        // 
        // lblCustomer
        // 
        lblCustomer.AutoSize = true;
        lblCustomer.Location = new Point(476, 76);
        lblCustomer.Name = "lblCustomer";
        lblCustomer.Size = new Size(79, 24);
        lblCustomer.TabIndex = 2;
        lblCustomer.Text = "العميل:";
        // 
        // lblCustomerReq
        // 
        lblCustomerReq.AutoSize = true;
        lblCustomerReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCustomerReq.ForeColor = Color.Red;
        lblCustomerReq.Location = new Point(458, 76);
        lblCustomerReq.Name = "lblCustomerReq";
        lblCustomerReq.Size = new Size(23, 24);
        lblCustomerReq.TabIndex = 5;
        lblCustomerReq.Text = "*";
        // 
        // tlpCustomerPicker
        // 
        tlpCustomerPicker.ColumnCount = 3;
        tlpCustomerPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        tlpCustomerPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCustomerPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
        tlpCustomerPicker.Controls.Add(txtCustomerId, 0, 0);
        tlpCustomerPicker.Controls.Add(txtSelectedCustomer, 1, 0);
        tlpCustomerPicker.Controls.Add(btnPickCustomer, 2, 0);
        tlpCustomerPicker.Location = new Point(370, 102);
        tlpCustomerPicker.Margin = new Padding(0);
        tlpCustomerPicker.Name = "tlpCustomerPicker";
        tlpCustomerPicker.RightToLeft = RightToLeft.Yes;
        tlpCustomerPicker.RowCount = 1;
        tlpCustomerPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCustomerPicker.Size = new Size(310, 32);
        tlpCustomerPicker.TabIndex = 2;
        // 
        // txtCustomerId
        // 
        txtCustomerId.BackColor = SystemColors.Control;
        txtCustomerId.BorderStyle = BorderStyle.FixedSingle;
        txtCustomerId.Dock = DockStyle.Fill;
        txtCustomerId.Enabled = false;
        txtCustomerId.Font = new Font("Tahoma", 10F);
        txtCustomerId.Location = new Point(250, 0);
        txtCustomerId.Margin = new Padding(0);
        txtCustomerId.Name = "txtCustomerId";
        txtCustomerId.ReadOnly = true;
        txtCustomerId.Size = new Size(60, 32);
        txtCustomerId.TabIndex = 2;
        txtCustomerId.TabStop = false;
        txtCustomerId.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtCustomerId, "رقم العميل في قاعدة البيانات");
        // 
        // txtSelectedCustomer
        // 
        txtSelectedCustomer.BackColor = Color.White;
        txtSelectedCustomer.BorderStyle = BorderStyle.FixedSingle;
        txtSelectedCustomer.Dock = DockStyle.Fill;
        txtSelectedCustomer.Font = new Font("Tahoma", 10F);
        txtSelectedCustomer.ForeColor = Color.FromArgb(33, 37, 41);
        txtSelectedCustomer.Location = new Point(125, 0);
        txtSelectedCustomer.Margin = new Padding(0);
        txtSelectedCustomer.Name = "txtSelectedCustomer";
        txtSelectedCustomer.PlaceholderText = "— اختر عميلاً —";
        txtSelectedCustomer.ReadOnly = true;
        txtSelectedCustomer.Size = new Size(125, 32);
        txtSelectedCustomer.TabIndex = 0;
        txtSelectedCustomer.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtSelectedCustomer, "العميل المختار لسند القبض");
        // 
        // btnPickCustomer
        // 
        btnPickCustomer.BackColor = Color.FromArgb(23, 162, 184);
        btnPickCustomer.Cursor = Cursors.Hand;
        btnPickCustomer.Dock = DockStyle.Fill;
        btnPickCustomer.FlatAppearance.BorderSize = 0;
        btnPickCustomer.FlatStyle = FlatStyle.Flat;
        btnPickCustomer.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickCustomer.ForeColor = Color.White;
        btnPickCustomer.Location = new Point(0, 0);
        btnPickCustomer.Margin = new Padding(0);
        btnPickCustomer.Name = "btnPickCustomer";
        btnPickCustomer.Padding = new Padding(12, 0, 12, 0);
        btnPickCustomer.Size = new Size(125, 32);
        btnPickCustomer.TabIndex = 1;
        btnPickCustomer.Text = "✅ اختيار عميل";
        toolTip.SetToolTip(btnPickCustomer, "اختيار العميل من قائمة العملاء بالبحث");
        btnPickCustomer.UseVisualStyleBackColor = false;
        btnPickCustomer.Click += btnPickCustomer_Click;
        // 
        // lblCashBox
        // 
        lblCashBox.AutoSize = true;
        lblCashBox.Location = new Point(125, 76);
        lblCashBox.Name = "lblCashBox";
        lblCashBox.Size = new Size(101, 24);
        lblCashBox.TabIndex = 3;
        lblCashBox.Text = "الصندوق:";
        // 
        // lblCashBoxReq
        // 
        lblCashBoxReq.AutoSize = true;
        lblCashBoxReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCashBoxReq.ForeColor = Color.Red;
        lblCashBoxReq.Location = new Point(107, 76);
        lblCashBoxReq.Name = "lblCashBoxReq";
        lblCashBoxReq.Size = new Size(23, 24);
        lblCashBoxReq.TabIndex = 6;
        lblCashBoxReq.Text = "*";
        // 
        // cmbCashBox
        // 
        cmbCashBox.BackColor = Color.White;
        cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCashBox.FlatStyle = FlatStyle.Flat;
        cmbCashBox.Location = new Point(20, 102);
        cmbCashBox.Name = "cmbCashBox";
        cmbCashBox.Size = new Size(330, 32);
        cmbCashBox.TabIndex = 3;
        // 
        // chkDefaultCashBox
        // 
        chkDefaultCashBox.AutoSize = true;
        chkDefaultCashBox.BackColor = Color.FromArgb(170, 220, 170);
        chkDefaultCashBox.Cursor = Cursors.Hand;
        chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultCashBox.ForeColor = Color.FromArgb(14, 82, 52);
        chkDefaultCashBox.Location = new Point(129, 138);
        chkDefaultCashBox.Name = "chkDefaultCashBox";
        chkDefaultCashBox.Size = new Size(112, 26);
        chkDefaultCashBox.TabIndex = 4;
        chkDefaultCashBox.Text = "افتراضي";
        toolTip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultCashBox.UseVisualStyleBackColor = false;
        // 
        // gbAmount
        // 
        gbAmount.BackColor = Color.FromArgb(170, 220, 170);
        gbAmount.Controls.Add(lblAmount);
        gbAmount.Controls.Add(lblAmountReq);
        gbAmount.Controls.Add(numAmount);
        gbAmount.Controls.Add(lblAmountValue);
        gbAmount.Controls.Add(lblPaymentMethod);
        gbAmount.Controls.Add(cmbPaymentMethod);
        gbAmount.Controls.Add(lblNotes);
        gbAmount.Controls.Add(txtNotes);
        gbAmount.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbAmount.ForeColor = Color.FromArgb(14, 82, 52);
        gbAmount.Location = new Point(10, 3);
        gbAmount.Name = "gbAmount";
        gbAmount.Size = new Size(700, 165);
        gbAmount.TabIndex = 1;
        gbAmount.TabStop = false;
        gbAmount.Text = "المبلغ والبيان";
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(489, 18);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(73, 24);
        lblAmount.TabIndex = 4;
        lblAmount.Text = "المبلغ:";
        // 
        // lblAmountReq
        // 
        lblAmountReq.AutoSize = true;
        lblAmountReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblAmountReq.ForeColor = Color.Red;
        lblAmountReq.Location = new Point(466, 18);
        lblAmountReq.Name = "lblAmountReq";
        lblAmountReq.Size = new Size(23, 24);
        lblAmountReq.TabIndex = 9;
        lblAmountReq.Text = "*";
        // 
        // numAmount
        // 
        numAmount.BackColor = Color.White;
        numAmount.DecimalPlaces = 2;
        numAmount.Location = new Point(370, 45);
        numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.RightToLeft = RightToLeft.Yes;
        numAmount.Size = new Size(310, 32);
        numAmount.TabIndex = 4;
        numAmount.TextAlign = HorizontalAlignment.Center;
        numAmount.ThousandsSeparator = true;
        numAmount.ValueChanged += numAmount_ValueChanged;
        // 
        // lblAmountValue
        // 
        lblAmountValue.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblAmountValue.ForeColor = Color.FromArgb(14, 82, 52);
        lblAmountValue.Location = new Point(499, 102);
        lblAmountValue.Name = "lblAmountValue";
        lblAmountValue.Size = new Size(195, 34);
        lblAmountValue.TabIndex = 5;
        lblAmountValue.Text = "0.00";
        lblAmountValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblPaymentMethod
        // 
        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(120, 14);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(130, 24);
        lblPaymentMethod.TabIndex = 6;
        lblPaymentMethod.Text = "طريقة الدفع:";
        // 
        // cmbPaymentMethod
        // 
        cmbPaymentMethod.BackColor = System.Drawing.Color.White;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FlatStyle = FlatStyle.Flat;
        cmbPaymentMethod.Font = new Font("Tahoma", 10F);
        cmbPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cmbPaymentMethod.Location = new Point(20, 45);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.RightToLeft = RightToLeft.Yes;
        cmbPaymentMethod.Size = new Size(330, 32);
        cmbPaymentMethod.TabIndex = 7;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Location = new Point(356, 112);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(69, 24);
        lblNotes.TabIndex = 8;
        lblNotes.Text = "البيان:";
        // 
        // txtNotes
        // 
        txtNotes.BackColor = Color.White;
        txtNotes.Location = new Point(20, 100);
        txtNotes.MaxLength = 500;
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.Size = new Size(330, 52);
        txtNotes.TabIndex = 5;
        // 
        // gbAllocations
        // 
        gbAllocations.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbAllocations.Controls.Add(lblInvoice);
        gbAllocations.Controls.Add(cmbInvoice);
        gbAllocations.Controls.Add(lblAllocationAmount);
        gbAllocations.Controls.Add(numAllocationAmount);
        gbAllocations.Controls.Add(btnAddAllocation);
        gbAllocations.Controls.Add(lblAllocationSummary);
        gbAllocations.Controls.Add(dgvAllocations);
        gbAllocations.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbAllocations.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbAllocations.Location = new Point(10, 174);
        gbAllocations.Name = "gbAllocations";
        gbAllocations.Size = new Size(1410, 135);
        gbAllocations.TabIndex = 2;
        gbAllocations.TabStop = false;
        gbAllocations.Text = "تخصيص السند للفواتير";
        // 
        // lblInvoice
        // 
        lblInvoice.AutoSize = true;
        lblInvoice.Location = new Point(1310, 28);
        lblInvoice.Name = "lblInvoice";
        lblInvoice.Size = new Size(75, 24);
        lblInvoice.TabIndex = 0;
        lblInvoice.Text = "الفاتورة:";
        // 
        // cmbInvoice
        // 
        cmbInvoice.BackColor = System.Drawing.Color.White;
        cmbInvoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbInvoice.FlatStyle = FlatStyle.Flat;
        cmbInvoice.Font = new Font("Tahoma", 10F);
        cmbInvoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cmbInvoice.Location = new Point(1010, 24);
        cmbInvoice.Name = "cmbInvoice";
        cmbInvoice.RightToLeft = RightToLeft.Yes;
        cmbInvoice.Size = new Size(290, 32);
        cmbInvoice.TabIndex = 1;
        // 
        // lblAllocationAmount
        // 
        lblAllocationAmount.AutoSize = true;
        lblAllocationAmount.Location = new Point(815, 28);
        lblAllocationAmount.Name = "lblAllocationAmount";
        lblAllocationAmount.Size = new Size(125, 24);
        lblAllocationAmount.TabIndex = 2;
        lblAllocationAmount.Text = "المبلغ المخصص:";
        // 
        // numAllocationAmount
        // 
        numAllocationAmount.BackColor = System.Drawing.Color.White;
        numAllocationAmount.DecimalPlaces = 2;
        numAllocationAmount.Location = new Point(620, 24);
        numAllocationAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numAllocationAmount.Name = "numAllocationAmount";
        numAllocationAmount.RightToLeft = RightToLeft.Yes;
        numAllocationAmount.Size = new Size(190, 32);
        numAllocationAmount.TabIndex = 3;
        numAllocationAmount.TextAlign = HorizontalAlignment.Center;
        numAllocationAmount.ThousandsSeparator = true;
        // 
        // btnAddAllocation
        // 
        btnAddAllocation.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnAddAllocation.Cursor = Cursors.Hand;
        btnAddAllocation.FlatStyle = FlatStyle.Flat;
        btnAddAllocation.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnAddAllocation.ForeColor = System.Drawing.Color.White;
        btnAddAllocation.Location = new Point(440, 23);
        btnAddAllocation.Name = "btnAddAllocation";
        btnAddAllocation.Size = new Size(160, 34);
        btnAddAllocation.TabIndex = 4;
        btnAddAllocation.Text = "➕ تخصيص";
        toolTip.SetToolTip(btnAddAllocation, "تخصيص جزء من مبلغ السند لفاتورة مبيعات مرحّلة");
        btnAddAllocation.UseVisualStyleBackColor = false;
        btnAddAllocation.Click += btnAddAllocation_Click;
        // 
        // lblAllocationSummary
        // 
        lblAllocationSummary.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblAllocationSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblAllocationSummary.Location = new Point(20, 28);
        lblAllocationSummary.Name = "lblAllocationSummary";
        lblAllocationSummary.Size = new Size(400, 26);
        lblAllocationSummary.TabIndex = 5;
        lblAllocationSummary.Text = "المخصص: 0.00 — غير المخصص: 0.00";
        lblAllocationSummary.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dgvAllocations
        // 
        dgvAllocations.AllowUserToAddRows = false;
        dgvAllocations.AllowUserToDeleteRows = false;
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvAllocations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        dgvAllocations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAllocations.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvAllocations.BorderStyle = BorderStyle.None;
        dgvAllocations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle6.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        dgvAllocations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
        dgvAllocations.ColumnHeadersHeight = 30;
        dgvAllocations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvAllocations.Columns.AddRange(new DataGridViewColumn[] { colAllocId, colAllocInvoiceNo, colAllocAmount });
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle7.Font = new Font("Tahoma", 9F);
        dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
        dgvAllocations.DefaultCellStyle = dataGridViewCellStyle7;
        dgvAllocations.EnableHeadersVisualStyles = false;
        dgvAllocations.GridColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        dgvAllocations.Location = new Point(20, 62);
        dgvAllocations.MultiSelect = false;
        dgvAllocations.Name = "dgvAllocations";
        dgvAllocations.ReadOnly = true;
        dgvAllocations.RowHeadersVisible = false;
        dgvAllocations.RowHeadersWidth = 62;
        dgvAllocations.RowTemplate.Height = 26;
        dgvAllocations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAllocations.Size = new Size(1370, 62);
        dgvAllocations.TabIndex = 6;
        // 
        // colAllocId
        // 
        colAllocId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colAllocId.DefaultCellStyle = dataGridViewCellStyle8;
        colAllocId.FillWeight = 8F;
        colAllocId.HeaderText = "الرقم";
        colAllocId.MinimumWidth = 60;
        colAllocId.Name = "colAllocId";
        colAllocId.ReadOnly = true;
        colAllocId.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colAllocInvoiceNo
        // 
        colAllocInvoiceNo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAllocInvoiceNo.FillWeight = 18F;
        colAllocInvoiceNo.HeaderText = "رقم الفاتورة";
        colAllocInvoiceNo.MinimumWidth = 80;
        colAllocInvoiceNo.Name = "colAllocInvoiceNo";
        colAllocInvoiceNo.ReadOnly = true;
        colAllocInvoiceNo.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colAllocAmount
        // 
        colAllocAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAllocAmount.FillWeight = 20F;
        colAllocAmount.HeaderText = "المبلغ المطبق";
        colAllocAmount.MinimumWidth = 100;
        colAllocAmount.Name = "colAllocAmount";
        colAllocAmount.ReadOnly = true;
        colAllocAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        lblMode.Text = "(( سندات القبض ))";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // frmCRUDCustomerReceiptsMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1432, 800);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmCRUDCustomerReceiptsMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "سندات القبض";
        Load += frmCustomerReceiptsMaster_Load;
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMain).EndInit();
        cmsRows.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        gbToolbar.ResumeLayout(false);
        gbToolbar.PerformLayout();
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFields.ResumeLayout(false);
        gbDocument.ResumeLayout(false);
        gbDocument.PerformLayout();
        tlpCustomerPicker.ResumeLayout(false);
        tlpCustomerPicker.PerformLayout();
        gbAmount.ResumeLayout(false);
        gbAmount.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        gbAllocations.ResumeLayout(false);
        gbAllocations.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAllocationAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvAllocations).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.GroupBox gbDocument;
    private System.Windows.Forms.Label lblReceiptNo;
    private System.Windows.Forms.TextBox txtReceiptNo;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblCustomer;
    private System.Windows.Forms.TableLayoutPanel tlpCustomerPicker;
    private System.Windows.Forms.TextBox txtCustomerId;
    private System.Windows.Forms.TextBox txtSelectedCustomer;
    private System.Windows.Forms.Button btnPickCustomer;
    private System.Windows.Forms.Label lblCashBox;
    private System.Windows.Forms.ComboBox cmbCashBox;
    private System.Windows.Forms.CheckBox chkDefaultCashBox;
    private System.Windows.Forms.GroupBox gbAmount;
    private System.Windows.Forms.Label lblAmount;
    private System.Windows.Forms.NumericUpDown numAmount;
    private System.Windows.Forms.Label lblAmountValue;
    private System.Windows.Forms.Label lblPaymentMethod;
    private System.Windows.Forms.ComboBox cmbPaymentMethod;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.TextBox txtNotes;
    private System.Windows.Forms.GroupBox gbAllocations;
    private System.Windows.Forms.Label lblInvoice;
    private System.Windows.Forms.ComboBox cmbInvoice;
    private System.Windows.Forms.Label lblAllocationAmount;
    private System.Windows.Forms.NumericUpDown numAllocationAmount;
    private System.Windows.Forms.Button btnAddAllocation;
    private System.Windows.Forms.Label lblAllocationSummary;
    private System.Windows.Forms.DataGridView dgvAllocations;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAllocId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAllocInvoiceNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAllocAmount;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnPost;
    private System.Windows.Forms.Button btnCancelDocument;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.GroupBox gbFilter;
    private System.Windows.Forms.Label lblFilterBy;
    private System.Windows.Forms.ComboBox cbFilterBy;
    private System.Windows.Forms.TextBox txtFilterValue;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cbStatus;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.DateTimePicker dtpFrom;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.Button btnRangeToday;
    private System.Windows.Forms.Button btnRangeMonth;
    private System.Windows.Forms.Button btnRange30;
    private System.Windows.Forms.CheckBox chkOnlyUnapplied;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.Label lblEmptyState;
    private System.Windows.Forms.DataGridView dgvMain;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentMethod;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCashBox;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.ContextMenuStrip cmsRows;
    private System.Windows.Forms.ToolStripMenuItem cmsEdit;
    private System.Windows.Forms.ToolStripMenuItem cmsPost;
    private System.Windows.Forms.ToolStripMenuItem cmsCancelDocument;
    private System.Windows.Forms.ToolStripSeparator cmsSeparator;
    private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.ToolTip liveTip;
    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.Label lblCustomerReq;
    private System.Windows.Forms.Label lblCashBoxReq;
    private System.Windows.Forms.Label lblAmountReq;
}
