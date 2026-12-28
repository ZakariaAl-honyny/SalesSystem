namespace SalesSystem.Desktop.Screens.CashDocuments.Forms;

partial class frmCashDocumentsMaster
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
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlGrid = new Panel();
        lblEmptyState = new Label();
        dgvMain = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colDocumentNo = new DataGridViewTextBoxColumn();
        colDate = new DataGridViewTextBoxColumn();
        colParty = new DataGridViewTextBoxColumn();
        colCashBox = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colPaymentMethod = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colOriginalDocumentNo = new DataGridViewTextBoxColumn();
        colNotes = new DataGridViewTextBoxColumn();
        cmsRows = new ContextMenuStrip(components);
        cmsEdit = new ToolStripMenuItem();
        cmsPost = new ToolStripMenuItem();
        cmsReverse = new ToolStripMenuItem();
        cmsCancelDocument = new ToolStripMenuItem();
        cmsSeparator = new ToolStripSeparator();
        cmsRefresh = new ToolStripMenuItem();
        pnlSummary = new Panel();
        lblSummary = new Label();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        txtFilterValue = new TextBox();
        lblStatus = new Label();
        cbStatus = new ComboBox();
        btnClearFilters = new Button();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        btnRangeToday = new Button();
        btnRangeMonth = new Button();
        btnRange30 = new Button();
        chkOnlyCancelled = new CheckBox();
        btnToggleFilters = new Button();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnEdit = new Button();
        btnPost = new Button();
        btnCancelDocument = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFields = new Panel();
        pnlDocType = new Panel();
        pnlLinkMode = new Panel();
        lblLinkModeChoice = new Label();
        rbLinkInvoice = new RadioButton();
        rbLinkOpen = new RadioButton();
        pnlParty = new Panel();
        lblPartyChoice = new Label();
        rbPartyCustomer = new RadioButton();
        rbPartySupplier = new RadioButton();
        rbPartyCashBox = new RadioButton();
        pnlOperation = new Panel();
        lblOperationChoice = new Label();
        rbOpReceipt = new RadioButton();
        rbOpPayment = new RadioButton();
        lblNoPartyHint = new Label();
        lblMode = new Label();
        toolTip = new ToolTip(components);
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
        pnlDocType.SuspendLayout();
        pnlLinkMode.SuspendLayout();
        pnlParty.SuspendLayout();
        pnlOperation.SuspendLayout();
        SuspendLayout();
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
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
        tlpRoot.Size = new Size(1495, 984);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlFields);
        pnlContent.Controls.Add(pnlDocType);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1495, 984);
        pnlContent.TabIndex = 0;
        // 
        // pnlGrid
        // 
        pnlGrid.Controls.Add(lblEmptyState);
        pnlGrid.Controls.Add(dgvMain);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 599);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(0, 10, 0, 0);
        pnlGrid.Size = new Size(1495, 353);
        pnlGrid.TabIndex = 6;
        // 
        // lblEmptyState
        // 
        lblEmptyState.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        lblEmptyState.Dock = DockStyle.Fill;
        lblEmptyState.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblEmptyState.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblEmptyState.Location = new Point(0, 10);
        lblEmptyState.Name = "lblEmptyState";
        lblEmptyState.Size = new Size(1495, 343);
        lblEmptyState.TabIndex = 1;
        lblEmptyState.Text = "لا توجد سندات قبض مطابقة للمعايير الحالية";
        lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyState.Visible = false;
        // 
        // dgvMain
        // 
        dgvMain.AllowUserToAddRows = false;
        dgvMain.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMain.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvMain.BorderStyle = BorderStyle.None;
        dgvMain.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvMain.ColumnHeadersHeight = 45;
        dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvMain.Columns.AddRange(new DataGridViewColumn[] { colId, colDocumentNo, colDate, colParty, colCashBox, colAmount, colPaymentMethod, colStatus, colOriginalDocumentNo, colNotes });
        dgvMain.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle4.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        dgvMain.DefaultCellStyle = dataGridViewCellStyle4;
        dgvMain.Dock = DockStyle.Fill;
        dgvMain.EnableHeadersVisualStyles = false;
        dgvMain.GridColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        dgvMain.Location = new Point(0, 10);
        dgvMain.MultiSelect = false;
        dgvMain.Name = "dgvMain";
        dgvMain.ReadOnly = true;
        dgvMain.RowHeadersVisible = false;
        dgvMain.RowHeadersWidth = 62;
        dgvMain.RowTemplate.Height = 32;
        dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMain.Size = new Size(1495, 343);
        dgvMain.TabIndex = 0;
        dgvMain.CellClick += dgvMain_CellClick;
        dgvMain.CellDoubleClick += dgvMain_CellDoubleClick;
        dgvMain.CellMouseDown += dgvMain_CellMouseDown;
        // 
        // colId
        // 
        colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colId.DataPropertyName = "Id";
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colId.DefaultCellStyle = dataGridViewCellStyle3;
        colId.FillWeight = 5F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 60;
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colDocumentNo
        // 
        colDocumentNo.DataPropertyName = "DocumentNo";
        colDocumentNo.FillWeight = 10F;
        colDocumentNo.HeaderText = "رقم السند";
        colDocumentNo.MinimumWidth = 8;
        colDocumentNo.Name = "colDocumentNo";
        colDocumentNo.ReadOnly = true;
        colDocumentNo.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colDate
        // 
        colDate.DataPropertyName = "DocumentDate";
        colDate.FillWeight = 12F;
        colDate.HeaderText = "التاريخ";
        colDate.MinimumWidth = 8;
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        colDate.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colParty
        // 
        colParty.DataPropertyName = "PartyDisplay";
        colParty.FillWeight = 24F;
        colParty.HeaderText = "العميل";
        colParty.MinimumWidth = 8;
        colParty.Name = "colParty";
        colParty.ReadOnly = true;
        colParty.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colCashBox
        // 
        colCashBox.DataPropertyName = "CashBoxDisplay";
        colCashBox.FillWeight = 14F;
        colCashBox.HeaderText = "الصندوق";
        colCashBox.MinimumWidth = 8;
        colCashBox.Name = "colCashBox";
        colCashBox.ReadOnly = true;
        colCashBox.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colAmount
        // 
        colAmount.DataPropertyName = "Amount";
        colAmount.FillWeight = 12F;
        colAmount.HeaderText = "المبلغ";
        colAmount.MinimumWidth = 8;
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        colAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPaymentMethod
        // 
        colPaymentMethod.DataPropertyName = "PaymentMethodName";
        colPaymentMethod.FillWeight = 12F;
        colPaymentMethod.HeaderText = "طريقة الدفع";
        colPaymentMethod.MinimumWidth = 8;
        colPaymentMethod.Name = "colPaymentMethod";
        colPaymentMethod.ReadOnly = true;
        colPaymentMethod.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "StatusName";
        colStatus.FillWeight = 10F;
        colStatus.HeaderText = "الحالة";
        colStatus.MinimumWidth = 8;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colOriginalDocumentNo
        // 
        colOriginalDocumentNo.DataPropertyName = "OriginalDocumentNo";
        colOriginalDocumentNo.FillWeight = 12F;
        colOriginalDocumentNo.HeaderText = "المستند الأصلي";
        colOriginalDocumentNo.MinimumWidth = 8;
        colOriginalDocumentNo.Name = "colOriginalDocumentNo";
        colOriginalDocumentNo.ReadOnly = true;
        colOriginalDocumentNo.SortMode = DataGridViewColumnSortMode.NotSortable;
        colOriginalDocumentNo.Visible = false;
        // 
        // colNotes
        // 
        colNotes.DataPropertyName = "Notes";
        colNotes.FillWeight = 20F;
        colNotes.HeaderText = "ملاحظات";
        colNotes.MinimumWidth = 8;
        colNotes.Name = "colNotes";
        colNotes.ReadOnly = true;
        colNotes.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // cmsRows
        // 
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { cmsEdit, cmsPost, cmsReverse, cmsCancelDocument, cmsSeparator, cmsRefresh });
        cmsRows.Name = "cmsRows";
        cmsRows.Size = new Size(214, 170);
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
        // cmsReverse
        // 
        cmsReverse.Name = "cmsReverse";
        cmsReverse.Size = new Size(213, 32);
        cmsReverse.Text = "↩ عكس السند";
        cmsReverse.Click += cmsReverse_Click;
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
        pnlSummary.Location = new Point(0, 952);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1495, 32);
        pnlSummary.TabIndex = 7;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblSummary.Location = new Point(0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1495, 32);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المعروض: 0 من 0 — إجمالي المبالغ: 0.00";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFilters
        // 
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 487);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1495, 112);
        pnlFilters.TabIndex = 5;
        // 
        // gbFilter
        // 
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(lblStatus);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Controls.Add(lblFrom);
        gbFilter.Controls.Add(dtpFrom);
        gbFilter.Controls.Add(lblTo);
        gbFilter.Controls.Add(dtpTo);
        gbFilter.Controls.Add(btnRangeToday);
        gbFilter.Controls.Add(btnRangeMonth);
        gbFilter.Controls.Add(btnRange30);
        gbFilter.Controls.Add(chkOnlyCancelled);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        gbFilter.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(10);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(1343, 104);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = System.Drawing.Color.White;
        txtFilterValue.Font = new Font("Tahoma", 9F);
        txtFilterValue.Location = new Point(734, 26);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "ابحث: العميل · رقم السند · البيان · المبلغ";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(510, 29);
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(1158, 63);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(67, 22);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "الحالة:";
        // 
        // cbStatus
        // 
        cbStatus.BackColor = System.Drawing.Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.FlatStyle = FlatStyle.Flat;
        cbStatus.Font = new Font("Tahoma", 9F);
        cbStatus.Location = new Point(1003, 60);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(145, 30);
        cbStatus.TabIndex = 4;
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
        // 
        // btnClearFilters
        // 
        btnClearFilters.AutoSize = true;
        btnClearFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClearFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClearFilters.Cursor = Cursors.Hand;
        btnClearFilters.Enabled = false;
        btnClearFilters.FlatAppearance.BorderSize = 0;
        btnClearFilters.FlatStyle = FlatStyle.Flat;
        btnClearFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClearFilters.ForeColor = System.Drawing.Color.White;
        btnClearFilters.Location = new Point(6, 22);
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
        // lblFrom
        // 
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(671, 28);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(43, 22);
        lblFrom.TabIndex = 5;
        lblFrom.Text = "من:";
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = System.Drawing.Color.White;
        dtpFrom.Font = new Font("Tahoma", 9F);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(524, 25);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.RightToLeft = RightToLeft.Yes;
        dtpFrom.Size = new Size(130, 29);
        dtpFrom.TabIndex = 6;
        dtpFrom.ValueChanged += dtpFrom_ValueChanged;
        // 
        // lblTo
        // 
        lblTo.AutoSize = true;
        lblTo.Location = new Point(458, 28);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(49, 22);
        lblTo.TabIndex = 7;
        lblTo.Text = "إلى:";
        // 
        // dtpTo
        // 
        dtpTo.BackColor = System.Drawing.Color.White;
        dtpTo.Font = new Font("Tahoma", 9F);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(311, 25);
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
        btnRangeToday.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnRangeToday.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        btnRangeToday.FlatStyle = FlatStyle.Flat;
        btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeToday.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        btnRangeToday.Location = new Point(599, 59);
        btnRangeToday.MaximumSize = new Size(0, 35);
        btnRangeToday.MinimumSize = new Size(0, 35);
        btnRangeToday.Name = "btnRangeToday";
        btnRangeToday.Padding = new Padding(12, 0, 12, 0);
        btnRangeToday.Size = new Size(121, 35);
        btnRangeToday.TabIndex = 9;
        btnRangeToday.Text = "📅 اليوم";
        toolTip.SetToolTip(btnRangeToday, "مستندات اليوم فقط");
        btnRangeToday.UseVisualStyleBackColor = false;
        btnRangeToday.Click += btnRangeToday_Click;
        // 
        // btnRangeMonth
        // 
        btnRangeMonth.AutoSize = true;
        btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeMonth.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnRangeMonth.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        btnRangeMonth.FlatStyle = FlatStyle.Flat;
        btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeMonth.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        btnRangeMonth.Location = new Point(427, 60);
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
        btnRange30.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnRange30.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        btnRange30.FlatStyle = FlatStyle.Flat;
        btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRange30.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        btnRange30.Location = new Point(246, 60);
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
        // chkOnlyCancelled
        // 
        chkOnlyCancelled.AutoSize = true;
        chkOnlyCancelled.FlatStyle = FlatStyle.Flat;
        chkOnlyCancelled.Font = new Font("Tahoma", 9F);
        chkOnlyCancelled.Location = new Point(883, 61);
        chkOnlyCancelled.Name = "chkOnlyCancelled";
        chkOnlyCancelled.Size = new Size(114, 26);
        chkOnlyCancelled.TabIndex = 12;
        chkOnlyCancelled.Text = "الملغاة فقط";
        toolTip.SetToolTip(chkOnlyCancelled, "المستندات الملغاة فقط");
        chkOnlyCancelled.UseVisualStyleBackColor = false;
        chkOnlyCancelled.CheckedChanged += chkOnlyCancelled_CheckedChanged;
        // 
        // btnToggleFilters
        // 
        btnToggleFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnToggleFilters.Cursor = Cursors.Hand;
        btnToggleFilters.Dock = DockStyle.Left;
        btnToggleFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        btnToggleFilters.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(240), Convert.ToInt32(240), Convert.ToInt32(240));
        btnToggleFilters.FlatStyle = FlatStyle.Popup;
        btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnToggleFilters.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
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
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 404);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1495, 83);
        gbToolbar.TabIndex = 4;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnNew);
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnEdit);
        flpToolbar.Controls.Add(btnPost);
        flpToolbar.Controls.Add(btnCancelDocument);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1483, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnNew
        // 
        btnNew.AutoSize = true;
        btnNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNew.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(13), Convert.ToInt32(110), Convert.ToInt32(253));
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnNew.ForeColor = System.Drawing.Color.White;
        btnNew.Location = new Point(1343, 7);
        btnNew.Margin = new Padding(6, 7, 6, 0);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.Size = new Size(122, 35);
        btnNew.TabIndex = 0;
        btnNew.Text = "🆕 جديد";
        toolTip.SetToolTip(btnNew, "مستند جديد (F2)");
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnSave.Enabled = false;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSave.ForeColor = System.Drawing.Color.White;
        btnSave.Location = new Point(1213, 7);
        btnSave.Margin = new Padding(6, 7, 6, 0);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(118, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "💾 حفظ";
        toolTip.SetToolTip(btnSave, "حفظ المستند (الإنشاء في T2 يُرحَّل فوراً)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnEdit
        // 
        btnEdit.AutoSize = true;
        btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnEdit.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(193), Convert.ToInt32(7));
        btnEdit.Enabled = false;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnEdit.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(30), Convert.ToInt32(41), Convert.ToInt32(59));
        btnEdit.Location = new Point(1071, 7);
        btnEdit.Margin = new Padding(6, 7, 6, 0);
        btnEdit.MaximumSize = new Size(0, 35);
        btnEdit.MinimumSize = new Size(0, 35);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new Padding(12, 0, 12, 0);
        btnEdit.Size = new Size(130, 35);
        btnEdit.TabIndex = 2;
        btnEdit.Text = "✏️ تعديل";
        toolTip.SetToolTip(btnEdit, "تعديل المصروف المسودة (F3 — T5 فقط)");
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Visible = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnPost
        // 
        btnPost.AutoSize = true;
        btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPost.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPost.Enabled = false;
        btnPost.FlatStyle = FlatStyle.Flat;
        btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPost.ForeColor = System.Drawing.Color.White;
        btnPost.Location = new Point(927, 7);
        btnPost.Margin = new Padding(6, 7, 6, 0);
        btnPost.MaximumSize = new Size(0, 35);
        btnPost.MinimumSize = new Size(0, 35);
        btnPost.Name = "btnPost";
        btnPost.Padding = new Padding(12, 0, 12, 0);
        btnPost.Size = new Size(132, 35);
        btnPost.TabIndex = 3;
        btnPost.Text = "📤 ترحيل";
        toolTip.SetToolTip(btnPost, "ترحيل المستند المسودة (F4)");
        btnPost.UseVisualStyleBackColor = false;
        btnPost.Click += btnPost_Click;
        // 
        // btnCancelDocument
        // 
        btnCancelDocument.AutoSize = true;
        btnCancelDocument.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCancelDocument.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(53), Convert.ToInt32(69));
        btnCancelDocument.Enabled = false;
        btnCancelDocument.FlatStyle = FlatStyle.Flat;
        btnCancelDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnCancelDocument.ForeColor = System.Drawing.Color.White;
        btnCancelDocument.Location = new Point(716, 7);
        btnCancelDocument.Margin = new Padding(6, 7, 6, 0);
        btnCancelDocument.MaximumSize = new Size(0, 35);
        btnCancelDocument.MinimumSize = new Size(0, 35);
        btnCancelDocument.Name = "btnCancelDocument";
        btnCancelDocument.Padding = new Padding(12, 0, 12, 0);
        btnCancelDocument.Size = new Size(199, 35);
        btnCancelDocument.TabIndex = 4;
        btnCancelDocument.Text = "🚫 إلغاء المستند";
        toolTip.SetToolTip(btnCancelDocument, "إلغاء المستند المسودة — المرحّل يُعكس بمستند عكس");
        btnCancelDocument.UseVisualStyleBackColor = false;
        btnCancelDocument.Click += btnCancelDocument_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = System.Drawing.Color.White;
        btnRefresh.Location = new Point(566, 7);
        btnRefresh.Margin = new Padding(6, 7, 6, 0);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 5;
        btnRefresh.Text = "🔄 تحديث";
        toolTip.SetToolTip(btnRefresh, "تحديث كل بيانات الشاشة (F5)");
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(423, 7);
        btnClose.Margin = new Padding(6, 7, 6, 0);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(131, 35);
        btnClose.TabIndex = 6;
        btnClose.TabStop = false;
        btnClose.Text = "✖ إغلاق";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFields
        // 
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 94);
        pnlFields.Name = "pnlFields";
        pnlFields.Padding = new Padding(6, 3, 6, 3);
        pnlFields.Size = new Size(1495, 310);
        pnlFields.TabIndex = 2;
        // 
        // pnlDocType
        // 
        pnlDocType.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(235), Convert.ToInt32(240), Convert.ToInt32(235));
        pnlDocType.Controls.Add(pnlLinkMode);
        pnlDocType.Controls.Add(pnlParty);
        pnlDocType.Controls.Add(pnlOperation);
        pnlDocType.Controls.Add(lblNoPartyHint);
        pnlDocType.Dock = DockStyle.Top;
        pnlDocType.Location = new Point(0, 50);
        pnlDocType.Name = "pnlDocType";
        pnlDocType.Padding = new Padding(6, 4, 6, 4);
        pnlDocType.Size = new Size(1495, 44);
        pnlDocType.TabIndex = 1;
        // 
        // pnlLinkMode
        // 
        pnlLinkMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(235), Convert.ToInt32(240), Convert.ToInt32(235));
        pnlLinkMode.Controls.Add(lblLinkModeChoice);
        pnlLinkMode.Controls.Add(rbLinkInvoice);
        pnlLinkMode.Controls.Add(rbLinkOpen);
        pnlLinkMode.Location = new Point(179, 5);
        pnlLinkMode.Name = "pnlLinkMode";
        pnlLinkMode.Size = new Size(540, 34);
        pnlLinkMode.TabIndex = 2;
        // 
        // lblLinkModeChoice
        // 
        lblLinkModeChoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblLinkModeChoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblLinkModeChoice.Location = new Point(430, 4);
        lblLinkModeChoice.Name = "lblLinkModeChoice";
        lblLinkModeChoice.Size = new Size(100, 24);
        lblLinkModeChoice.TabIndex = 0;
        lblLinkModeChoice.Text = "نوع الربط:";
        lblLinkModeChoice.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // rbLinkInvoice
        // 
        rbLinkInvoice.AutoSize = true;
        rbLinkInvoice.Checked = true;
        rbLinkInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbLinkInvoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbLinkInvoice.Location = new Point(275, 4);
        rbLinkInvoice.Name = "rbLinkInvoice";
        rbLinkInvoice.Size = new Size(137, 28);
        rbLinkInvoice.TabIndex = 5;
        rbLinkInvoice.TabStop = true;
        rbLinkInvoice.Text = "ربط بفاتورة";
        rbLinkInvoice.UseVisualStyleBackColor = false;
        rbLinkInvoice.CheckedChanged += rbLinkMode_CheckedChanged;
        // 
        // rbLinkOpen
        // 
        rbLinkOpen.AutoSize = true;
        rbLinkOpen.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbLinkOpen.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbLinkOpen.Location = new Point(16, 4);
        rbLinkOpen.Name = "rbLinkOpen";
        rbLinkOpen.Size = new Size(248, 28);
        rbLinkOpen.TabIndex = 6;
        rbLinkOpen.Text = "مبلغ مفتوح (بدون ربط)";
        rbLinkOpen.UseVisualStyleBackColor = false;
        rbLinkOpen.CheckedChanged += rbLinkMode_CheckedChanged;
        // 
        // pnlParty
        // 
        pnlParty.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(235), Convert.ToInt32(240), Convert.ToInt32(235));
        pnlParty.Controls.Add(lblPartyChoice);
        pnlParty.Controls.Add(rbPartyCustomer);
        pnlParty.Controls.Add(rbPartySupplier);
        pnlParty.Controls.Add(rbPartyCashBox);
        pnlParty.Location = new Point(1057, 5);
        pnlParty.Name = "pnlParty";
        pnlParty.Size = new Size(426, 34);
        pnlParty.TabIndex = 0;
        // 
        // lblPartyChoice
        // 
        lblPartyChoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPartyChoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPartyChoice.Location = new Point(310, 5);
        lblPartyChoice.Name = "lblPartyChoice";
        lblPartyChoice.Size = new Size(104, 24);
        lblPartyChoice.TabIndex = 2;
        lblPartyChoice.Text = "الطرف:";
        lblPartyChoice.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // rbPartyCustomer
        // 
        rbPartyCustomer.AutoSize = true;
        rbPartyCustomer.Checked = true;
        rbPartyCustomer.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbPartyCustomer.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbPartyCustomer.Location = new Point(204, 4);
        rbPartyCustomer.Name = "rbPartyCustomer";
        rbPartyCustomer.Size = new Size(86, 28);
        rbPartyCustomer.TabIndex = 0;
        rbPartyCustomer.TabStop = true;
        rbPartyCustomer.Text = "عميل";
        rbPartyCustomer.UseVisualStyleBackColor = false;
        rbPartyCustomer.CheckedChanged += rbKind_CheckedChanged;
        // 
        // rbPartySupplier
        // 
        rbPartySupplier.AutoSize = true;
        rbPartySupplier.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbPartySupplier.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbPartySupplier.Location = new Point(112, 4);
        rbPartySupplier.Name = "rbPartySupplier";
        rbPartySupplier.Size = new Size(78, 28);
        rbPartySupplier.TabIndex = 1;
        rbPartySupplier.Text = "مورد";
        rbPartySupplier.UseVisualStyleBackColor = false;
        rbPartySupplier.CheckedChanged += rbKind_CheckedChanged;
        // 
        // rbPartyCashBox
        // 
        rbPartyCashBox.AutoSize = true;
        rbPartyCashBox.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbPartyCashBox.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbPartyCashBox.Location = new Point(3, 2);
        rbPartyCashBox.Name = "rbPartyCashBox";
        rbPartyCashBox.Size = new Size(105, 28);
        rbPartyCashBox.TabIndex = 2;
        rbPartyCashBox.Text = "صندوق";
        rbPartyCashBox.UseVisualStyleBackColor = false;
        rbPartyCashBox.CheckedChanged += rbKind_CheckedChanged;
        // 
        // pnlOperation
        // 
        pnlOperation.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(235), Convert.ToInt32(240), Convert.ToInt32(235));
        pnlOperation.Controls.Add(lblOperationChoice);
        pnlOperation.Controls.Add(rbOpReceipt);
        pnlOperation.Controls.Add(rbOpPayment);
        pnlOperation.Location = new Point(731, 5);
        pnlOperation.Name = "pnlOperation";
        pnlOperation.Size = new Size(320, 34);
        pnlOperation.TabIndex = 1;
        // 
        // lblOperationChoice
        // 
        lblOperationChoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblOperationChoice.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblOperationChoice.Location = new Point(210, 5);
        lblOperationChoice.Name = "lblOperationChoice";
        lblOperationChoice.Size = new Size(104, 24);
        lblOperationChoice.TabIndex = 2;
        lblOperationChoice.Text = "العملية:";
        lblOperationChoice.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // rbOpReceipt
        // 
        rbOpReceipt.AutoSize = true;
        rbOpReceipt.Checked = true;
        rbOpReceipt.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbOpReceipt.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbOpReceipt.Location = new Point(116, 4);
        rbOpReceipt.Name = "rbOpReceipt";
        rbOpReceipt.Size = new Size(84, 28);
        rbOpReceipt.TabIndex = 3;
        rbOpReceipt.TabStop = true;
        rbOpReceipt.Text = "قبض";
        rbOpReceipt.UseVisualStyleBackColor = false;
        rbOpReceipt.CheckedChanged += rbKind_CheckedChanged;
        // 
        // rbOpPayment
        // 
        rbOpPayment.AutoSize = true;
        rbOpPayment.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        rbOpPayment.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rbOpPayment.Location = new Point(24, 4);
        rbOpPayment.Name = "rbOpPayment";
        rbOpPayment.Size = new Size(84, 28);
        rbOpPayment.TabIndex = 4;
        rbOpPayment.Text = "صرف";
        rbOpPayment.UseVisualStyleBackColor = false;
        rbOpPayment.CheckedChanged += rbKind_CheckedChanged;
        // 
        // lblNoPartyHint
        // 
        lblNoPartyHint.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(235), Convert.ToInt32(240), Convert.ToInt32(235));
        lblNoPartyHint.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblNoPartyHint.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblNoPartyHint.Location = new Point(365, 10);
        lblNoPartyHint.Name = "lblNoPartyHint";
        lblNoPartyHint.Size = new Size(350, 24);
        lblNoPartyHint.TabIndex = 5;
        lblNoPartyHint.Text = "إيراد نقدي للصندوق — غير متاح حالياً";
        lblNoPartyHint.TextAlign = ContentAlignment.MiddleRight;
        lblNoPartyHint.Visible = false;
        // 
        // lblMode
        // 
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1495, 50);
        lblMode.TabIndex = 0;
        lblMode.Text = "سند قبض عميل — وضع العرض";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // frmCashDocumentsMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ClientSize = new Size(1495, 984);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "frmCashDocumentsMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "السندات النقدية";
        Load += frmCashDocumentsMaster_Load;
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
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFields.ResumeLayout(false);
        pnlDocType.ResumeLayout(false);
        pnlLinkMode.ResumeLayout(false);
        pnlLinkMode.PerformLayout();
        pnlParty.ResumeLayout(false);
        pnlParty.PerformLayout();
        pnlOperation.ResumeLayout(false);
        pnlOperation.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlDocType;
    private System.Windows.Forms.Panel pnlLinkMode;
    private System.Windows.Forms.Label lblLinkModeChoice;
    private System.Windows.Forms.RadioButton rbLinkInvoice;
    private System.Windows.Forms.RadioButton rbLinkOpen;
    private System.Windows.Forms.Panel pnlParty;
    private System.Windows.Forms.Label lblPartyChoice;
    private System.Windows.Forms.RadioButton rbPartyCustomer;
    private System.Windows.Forms.RadioButton rbPartySupplier;
    private System.Windows.Forms.RadioButton rbPartyCashBox;
    private System.Windows.Forms.Panel pnlOperation;
    private System.Windows.Forms.Label lblOperationChoice;
    private System.Windows.Forms.RadioButton rbOpReceipt;
    private System.Windows.Forms.RadioButton rbOpPayment;
    private System.Windows.Forms.Label lblNoPartyHint;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnPost;
    private System.Windows.Forms.Button btnCancelDocument;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.GroupBox gbFilter;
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
    private System.Windows.Forms.CheckBox chkOnlyCancelled;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.Label lblEmptyState;
    private System.Windows.Forms.DataGridView dgvMain;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDocumentNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colParty;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCashBox;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentMethod;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOriginalDocumentNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.ContextMenuStrip cmsRows;
    private System.Windows.Forms.ToolStripMenuItem cmsEdit;
    private System.Windows.Forms.ToolStripMenuItem cmsPost;
    private System.Windows.Forms.ToolStripMenuItem cmsReverse;
    private System.Windows.Forms.ToolStripMenuItem cmsCancelDocument;
    private System.Windows.Forms.ToolStripSeparator cmsSeparator;
    private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
    private System.Windows.Forms.ToolTip toolTip;
}
