namespace SalesSystem.Desktop.Screens.Payments.Forms;

partial class frmCRUDSupplierPaymentsMaster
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
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlGrid = new Panel();
        lblEmptyState = new Label();
        dgvMain = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colPaymentNo = new DataGridViewTextBoxColumn();
        colDate = new DataGridViewTextBoxColumn();
        colSupplier = new DataGridViewTextBoxColumn();
        colCashBox = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colPaymentMethod = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colNotes = new DataGridViewTextBoxColumn();
        cmsRows = new ContextMenuStrip(components);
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
        chkOnlyCancelled = new CheckBox();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnCancelDocument = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFields = new Panel();
        gbDocument = new GroupBox();
        lblSupplier = new Label();
        lblSupplierReq = new Label();
        tlpSupplierPicker = new TableLayoutPanel();
        txtSupplierId = new TextBox();
        txtSelectedSupplier = new TextBox();
        btnPickSupplier = new Button();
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
        lblPaymentNo = new Label();
        txtPaymentNo = new TextBox();
        lblNotes = new Label();
        txtNotes = new TextBox();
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
        tlpSupplierPicker.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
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
        tlpRoot.Size = new Size(1495, 834);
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
        pnlContent.Size = new Size(1495, 834);
        pnlContent.TabIndex = 0;
        // 
        // pnlGrid
        // 
        pnlGrid.Controls.Add(lblEmptyState);
        pnlGrid.Controls.Add(dgvMain);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 555);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(0, 10, 0, 0);
        pnlGrid.Size = new Size(1495, 247);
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
        lblEmptyState.Size = new Size(1495, 237);
        lblEmptyState.TabIndex = 1;
        lblEmptyState.Text = "لا توجد سندات صرف مطابقة للمعايير الحالية";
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
        dgvMain.Columns.AddRange(new DataGridViewColumn[] { colId, colPaymentNo, colDate, colSupplier, colCashBox, colAmount, colPaymentMethod, colStatus, colNotes });
        dgvMain.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle10.BackColor = Color.White;
        dataGridViewCellStyle10.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle10.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
        dgvMain.DefaultCellStyle = dataGridViewCellStyle10;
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
        dgvMain.Size = new Size(1495, 237);
        dgvMain.TabIndex = 0;
        dgvMain.CellClick += dgvMain_CellClick;
        // 
        // colId
        // 
        colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colId.DataPropertyName = "Id";
        dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colId.DefaultCellStyle = dataGridViewCellStyle8;
        colId.FillWeight = 5F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 60;
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPaymentNo
        // 
        colPaymentNo.DataPropertyName = "PaymentNo";
        colPaymentNo.FillWeight = 10F;
        colPaymentNo.HeaderText = "رقم السند";
        colPaymentNo.MinimumWidth = 8;
        colPaymentNo.Name = "colPaymentNo";
        colPaymentNo.ReadOnly = true;
        // 
        // colDate
        // 
        colDate.DataPropertyName = "PaymentDate";
        colDate.FillWeight = 12F;
        colDate.HeaderText = "التاريخ";
        colDate.MinimumWidth = 8;
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        // 
        // colSupplier
        // 
        colSupplier.DataPropertyName = "SupplierName";
        colSupplier.FillWeight = 24F;
        colSupplier.HeaderText = "المورد";
        colSupplier.MinimumWidth = 8;
        colSupplier.Name = "colSupplier";
        colSupplier.ReadOnly = true;
        // 
        // colCashBox
        // 
        colCashBox.DataPropertyName = "CashBoxName";
        colCashBox.FillWeight = 14F;
        colCashBox.HeaderText = "الصندوق";
        colCashBox.MinimumWidth = 8;
        colCashBox.Name = "colCashBox";
        colCashBox.ReadOnly = true;
        // 
        // colAmount
        // 
        colAmount.DataPropertyName = "Amount";
        colAmount.FillWeight = 12F;
        colAmount.HeaderText = "المبلغ";
        colAmount.MinimumWidth = 8;
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        // 
        // colPaymentMethod
        // 
        colPaymentMethod.DataPropertyName = "PaymentMethodName";
        colPaymentMethod.FillWeight = 12F;
        colPaymentMethod.HeaderText = "طريقة الدفع";
        colPaymentMethod.MinimumWidth = 8;
        colPaymentMethod.Name = "colPaymentMethod";
        colPaymentMethod.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "StatusName";
        colStatus.FillWeight = 10F;
        colStatus.HeaderText = "الحالة";
        colStatus.MinimumWidth = 8;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // colNotes
        // 
        colNotes.DataPropertyName = "Notes";
        colNotes.FillWeight = 20F;
        colNotes.HeaderText = "ملاحظات";
        colNotes.MinimumWidth = 8;
        colNotes.Name = "colNotes";
        colNotes.ReadOnly = true;
        // 
        // cmsRows
        // 
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { cmsCancelDocument, cmsSeparator, cmsRefresh });
        cmsRows.Name = "cmsRows";
        cmsRows.Size = new Size(198, 74);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // cmsCancelDocument
        // 
        cmsCancelDocument.Name = "cmsCancelDocument";
        cmsCancelDocument.Size = new Size(197, 32);
        cmsCancelDocument.Text = "↺ إلغاء السند";
        cmsCancelDocument.Click += cmsCancelDocument_Click;
        // 
        // cmsSeparator
        // 
        cmsSeparator.Name = "cmsSeparator";
        cmsSeparator.Size = new Size(194, 6);
        // 
        // cmsRefresh
        // 
        cmsRefresh.Name = "cmsRefresh";
        cmsRefresh.Size = new Size(197, 32);
        cmsRefresh.Text = "🔄 تحديث (F5)";
        cmsRefresh.Click += cmsRefresh_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 802);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1495, 32);
        pnlSummary.TabIndex = 5;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1495, 32);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المعروض: 0 من 0";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFilters
        // 
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 443);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1495, 112);
        pnlFilters.TabIndex = 3;
        // 
        // gbFilter
        // 
        gbFilter.Controls.Add(lblFilterBy);
        gbFilter.Controls.Add(cbFilterBy);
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
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Location = new Point(1158, 29);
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
        cbFilterBy.Items.AddRange(new object[] { "المورد", "رقم السند", "البيان", "المبلغ" });
        cbFilterBy.Location = new Point(1003, 26);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.Size = new Size(145, 30);
        cbFilterBy.TabIndex = 1;
        cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.Font = new Font("Tahoma", 9F);
        txtFilterValue.Location = new Point(734, 26);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "اكتب قيمة التصفية...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(259, 29);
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
        cbStatus.BackColor = Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.FlatStyle = FlatStyle.Flat;
        cbStatus.Font = new Font("Tahoma", 9F);
        cbStatus.Location = new Point(1003, 60);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(145, 30);
        cbStatus.TabIndex = 4;
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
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
        dtpFrom.BackColor = Color.White;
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
        dtpTo.BackColor = Color.White;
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
        btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeToday.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeToday.FlatStyle = FlatStyle.Flat;
        btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeToday.ForeColor = Color.FromArgb(14, 82, 52);
        btnRangeToday.Location = new Point(599, 59);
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
        btnRange30.BackColor = Color.FromArgb(248, 249, 250);
        btnRange30.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRange30.FlatStyle = FlatStyle.Flat;
        btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRange30.ForeColor = Color.FromArgb(14, 82, 52);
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
        toolTip.SetToolTip(chkOnlyCancelled, "سندات الصرف الملغاة فقط");
        chkOnlyCancelled.UseVisualStyleBackColor = false;
        chkOnlyCancelled.CheckedChanged += chkOnlyCancelled_CheckedChanged;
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
        gbToolbar.Location = new Point(0, 360);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1495, 83);
        gbToolbar.TabIndex = 2;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnNew);
        flpToolbar.Controls.Add(btnSave);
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
        btnNew.BackColor = Color.FromArgb(13, 110, 253);
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(1343, 7);
        btnNew.Margin = new Padding(6, 7, 6, 0);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.Size = new Size(122, 35);
        btnNew.TabIndex = 0;
        btnNew.Text = "🆕 جديد";
        toolTip.SetToolTip(btnNew, "سند صرف جديد (F2)");
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.FromArgb(25, 135, 84);
        btnSave.Enabled = false;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(1213, 7);
        btnSave.Margin = new Padding(6, 7, 6, 0);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(118, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "💾 حفظ";
        toolTip.SetToolTip(btnSave, "حفظ سند الصرف (وضع الإضافة)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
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
        btnCancelDocument.Location = new Point(1032, 7);
        btnCancelDocument.Margin = new Padding(6, 7, 6, 0);
        btnCancelDocument.MaximumSize = new Size(0, 35);
        btnCancelDocument.MinimumSize = new Size(0, 35);
        btnCancelDocument.Name = "btnCancelDocument";
        btnCancelDocument.Padding = new Padding(12, 0, 12, 0);
        btnCancelDocument.Size = new Size(169, 35);
        btnCancelDocument.TabIndex = 2;
        btnCancelDocument.Text = "↺ إلغاء السند";
        toolTip.SetToolTip(btnCancelDocument, "إلغاء السند (بديل الحذف — لا حذف على سند الصرف)");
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
        btnRefresh.Location = new Point(882, 7);
        btnRefresh.Margin = new Padding(6, 7, 6, 0);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 3;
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
        btnClose.Location = new Point(739, 7);
        btnClose.Margin = new Padding(6, 7, 6, 0);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(131, 35);
        btnClose.TabIndex = 4;
        btnClose.TabStop = false;
        btnClose.Text = "✖ إغلاق";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFields
        // 
        pnlFields.Controls.Add(gbDocument);
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 50);
        pnlFields.Name = "pnlFields";
        pnlFields.Padding = new Padding(6, 3, 6, 3);
        pnlFields.Size = new Size(1495, 310);
        pnlFields.TabIndex = 1;
        // 
        // gbDocument
        // 
        gbDocument.BackColor = Color.FromArgb(170, 220, 170);
        gbDocument.Controls.Add(lblSupplier);
        gbDocument.Controls.Add(lblSupplierReq);
        gbDocument.Controls.Add(tlpSupplierPicker);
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
        gbDocument.Controls.Add(lblPaymentNo);
        gbDocument.Controls.Add(txtPaymentNo);
        gbDocument.Controls.Add(lblNotes);
        gbDocument.Controls.Add(txtNotes);
        gbDocument.Dock = DockStyle.Fill;
        gbDocument.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbDocument.ForeColor = Color.FromArgb(14, 82, 52);
        gbDocument.Location = new Point(6, 3);
        gbDocument.Name = "gbDocument";
        gbDocument.Size = new Size(1483, 304);
        gbDocument.TabIndex = 0;
        gbDocument.TabStop = false;
        gbDocument.Text = "بيانات سند الصرف";
        // 
        // lblSupplier
        // 
        lblSupplier.AutoSize = true;
        lblSupplier.Location = new Point(1368, 24);
        lblSupplier.Name = "lblSupplier";
        lblSupplier.Size = new Size(74, 24);
        lblSupplier.TabIndex = 13;
        lblSupplier.Text = "المورد:";
        // 
        // lblSupplierReq
        // 
        lblSupplierReq.AutoSize = true;
        lblSupplierReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSupplierReq.ForeColor = Color.Red;
        lblSupplierReq.Location = new Point(1343, 24);
        lblSupplierReq.Name = "lblSupplierReq";
        lblSupplierReq.Size = new Size(23, 24);
        lblSupplierReq.TabIndex = 14;
        lblSupplierReq.Text = "*";
        // 
        // tlpSupplierPicker
        // 
        tlpSupplierPicker.ColumnCount = 3;
        tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSupplierPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
        tlpSupplierPicker.Controls.Add(txtSupplierId, 0, 0);
        tlpSupplierPicker.Controls.Add(txtSelectedSupplier, 1, 0);
        tlpSupplierPicker.Controls.Add(btnPickSupplier, 2, 0);
        tlpSupplierPicker.Location = new Point(760, 50);
        tlpSupplierPicker.Margin = new Padding(0);
        tlpSupplierPicker.Name = "tlpSupplierPicker";
        tlpSupplierPicker.RightToLeft = RightToLeft.Yes;
        tlpSupplierPicker.RowCount = 1;
        tlpSupplierPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSupplierPicker.Size = new Size(682, 32);
        tlpSupplierPicker.TabIndex = 0;
        // 
        // txtSupplierId
        // 
        txtSupplierId.BackColor = SystemColors.Control;
        txtSupplierId.BorderStyle = BorderStyle.FixedSingle;
        txtSupplierId.Dock = DockStyle.Fill;
        txtSupplierId.Enabled = false;
        txtSupplierId.Font = new Font("Tahoma", 10F);
        txtSupplierId.Location = new Point(622, 0);
        txtSupplierId.Margin = new Padding(0);
        txtSupplierId.Name = "txtSupplierId";
        txtSupplierId.ReadOnly = true;
        txtSupplierId.Size = new Size(60, 32);
        txtSupplierId.TabIndex = 2;
        txtSupplierId.TabStop = false;
        txtSupplierId.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtSupplierId, "رقم المورد في قاعدة البيانات");
        // 
        // txtSelectedSupplier
        // 
        txtSelectedSupplier.BackColor = Color.White;
        txtSelectedSupplier.BorderStyle = BorderStyle.FixedSingle;
        txtSelectedSupplier.Dock = DockStyle.Fill;
        txtSelectedSupplier.Font = new Font("Tahoma", 10F);
        txtSelectedSupplier.ForeColor = Color.FromArgb(33, 37, 41);
        txtSelectedSupplier.Location = new Point(144, 0);
        txtSelectedSupplier.Margin = new Padding(0);
        txtSelectedSupplier.Name = "txtSelectedSupplier";
        txtSelectedSupplier.PlaceholderText = "— اختر مورداً —";
        txtSelectedSupplier.ReadOnly = true;
        txtSelectedSupplier.Size = new Size(478, 32);
        txtSelectedSupplier.TabIndex = 1;
        txtSelectedSupplier.TabStop = false;
        txtSelectedSupplier.TextAlign = HorizontalAlignment.Center;
        toolTip.SetToolTip(txtSelectedSupplier, "المورد المختار لسند الصرف");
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
        btnPickSupplier.Margin = new Padding(0);
        btnPickSupplier.Name = "btnPickSupplier";
        btnPickSupplier.Size = new Size(144, 32);
        btnPickSupplier.TabIndex = 0;
        btnPickSupplier.Text = "✅ اختيار مورد";
        toolTip.SetToolTip(btnPickSupplier, "اختيار المورد من قائمة الموردين بالبحث");
        btnPickSupplier.UseVisualStyleBackColor = false;
        btnPickSupplier.Click += btnPickSupplier_Click;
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
        txtSelectedInvoice.BackColor = Color.White;
        txtSelectedInvoice.BorderStyle = BorderStyle.FixedSingle;
        txtSelectedInvoice.Font = new Font("Tahoma", 9F);
        txtSelectedInvoice.ForeColor = Color.FromArgb(33, 37, 41);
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
        btnPickInvoice.BackColor = Color.FromArgb(23, 162, 184);
        btnPickInvoice.Cursor = Cursors.Hand;
        btnPickInvoice.Enabled = false;
        btnPickInvoice.FlatAppearance.BorderSize = 0;
        btnPickInvoice.FlatStyle = FlatStyle.Flat;
        btnPickInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickInvoice.ForeColor = Color.White;
        btnPickInvoice.Location = new Point(204, 50);
        btnPickInvoice.MaximumSize = new Size(0, 35);
        btnPickInvoice.MinimumSize = new Size(0, 35);
        btnPickInvoice.Name = "btnPickInvoice";
        btnPickInvoice.Padding = new Padding(12, 0, 12, 0);
        btnPickInvoice.Size = new Size(186, 35);
        btnPickInvoice.TabIndex = 1;
        btnPickInvoice.Text = "📄 اختيار فاتورة";
        toolTip.SetToolTip(btnPickInvoice, "اختيار فاتورة شراء مُرحّلة غير مسددة للمورد المحدد (إلزامي وجود مورد أولاً)");
        btnPickInvoice.UseVisualStyleBackColor = false;
        btnPickInvoice.Click += btnPickInvoice_Click;
        // 
        // btnClearInvoice
        // 
        btnClearInvoice.AutoSize = true;
        btnClearInvoice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClearInvoice.BackColor = Color.FromArgb(108, 117, 125);
        btnClearInvoice.Cursor = Cursors.Hand;
        btnClearInvoice.Enabled = false;
        btnClearInvoice.FlatAppearance.BorderSize = 0;
        btnClearInvoice.FlatStyle = FlatStyle.Flat;
        btnClearInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClearInvoice.ForeColor = Color.White;
        btnClearInvoice.Location = new Point(36, 50);
        btnClearInvoice.MaximumSize = new Size(0, 35);
        btnClearInvoice.MinimumSize = new Size(0, 35);
        btnClearInvoice.Name = "btnClearInvoice";
        btnClearInvoice.Padding = new Padding(12, 0, 12, 0);
        btnClearInvoice.Size = new Size(176, 35);
        btnClearInvoice.TabIndex = 2;
        btnClearInvoice.Text = "✖ تفريغ الربط";
        toolTip.SetToolTip(btnClearInvoice, "إلغاء ربط الفاتورة بالسداد مع بقاء المبلغ كما هو");
        btnClearInvoice.UseVisualStyleBackColor = false;
        btnClearInvoice.Click += btnClearInvoice_Click;
        // 
        // lblInvoiceDetails
        // 
        lblInvoiceDetails.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
        lblInvoiceDetails.ForeColor = Color.FromArgb(14, 82, 52);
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
        lblAmountReq.ForeColor = Color.Red;
        lblAmountReq.Location = new Point(1344, 108);
        lblAmountReq.Name = "lblAmountReq";
        lblAmountReq.Size = new Size(23, 24);
        lblAmountReq.TabIndex = 16;
        lblAmountReq.Text = "*";
        // 
        // numAmount
        // 
        numAmount.BackColor = Color.White;
        numAmount.DecimalPlaces = 2;
        numAmount.Location = new Point(1052, 134);
        numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.RightToLeft = RightToLeft.Yes;
        numAmount.Size = new Size(390, 32);
        numAmount.TabIndex = 3;
        numAmount.TextAlign = HorizontalAlignment.Center;
        numAmount.ThousandsSeparator = true;
        toolTip.SetToolTip(numAmount, "المبلغ المدفوع — يظهر تفقيطه بالحروف تلقائياً (إلزامي)");
        numAmount.ValueChanged += numAmount_ValueChanged;
        // 
        // lblAmountValue
        // 
        lblAmountValue.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblAmountValue.ForeColor = Color.FromArgb(14, 82, 52);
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
        lblCashBoxReq.ForeColor = Color.Red;
        lblCashBoxReq.Location = new Point(610, 108);
        lblCashBoxReq.Name = "lblCashBoxReq";
        lblCashBoxReq.Size = new Size(23, 24);
        lblCashBoxReq.TabIndex = 19;
        lblCashBoxReq.Text = "*";
        // 
        // cmbCashBox
        // 
        cmbCashBox.BackColor = Color.White;
        cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCashBox.FlatStyle = FlatStyle.Flat;
        cmbCashBox.Location = new Point(186, 134);
        cmbCashBox.Name = "cmbCashBox";
        cmbCashBox.Size = new Size(550, 32);
        cmbCashBox.TabIndex = 4;
        toolTip.SetToolTip(cmbCashBox, "الصندوق الذي يُخصم منه المبلغ (إلزامي)");
        // 
        // chkDefaultCashBox
        // 
        chkDefaultCashBox.AutoSize = true;
        chkDefaultCashBox.BackColor = Color.FromArgb(170, 220, 170);
        chkDefaultCashBox.Cursor = Cursors.Hand;
        chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultCashBox.ForeColor = Color.FromArgb(14, 82, 52);
        chkDefaultCashBox.Location = new Point(68, 137);
        chkDefaultCashBox.Name = "chkDefaultCashBox";
        chkDefaultCashBox.Size = new Size(112, 26);
        chkDefaultCashBox.TabIndex = 5;
        chkDefaultCashBox.Text = "افتراضي";
        toolTip.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultCashBox.UseVisualStyleBackColor = false;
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
        cmbPaymentMethod.BackColor = Color.White;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FlatStyle = FlatStyle.Flat;
        cmbPaymentMethod.Font = new Font("Tahoma", 9F);
        cmbPaymentMethod.Location = new Point(990, 200);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(452, 30);
        cmbPaymentMethod.TabIndex = 6;
        toolTip.SetToolTip(cmbPaymentMethod, "طريقة الدفع (وصفية) — المبلغ يُخصم من الصندوق المختار أياً كانت الطريقة");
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
        dtpDate.BackColor = Color.White;
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(522, 200);
        dtpDate.Name = "dtpDate";
        dtpDate.RightToLeft = RightToLeft.Yes;
        dtpDate.Size = new Size(452, 32);
        dtpDate.TabIndex = 7;
        toolTip.SetToolTip(dtpDate, "تاريخ سند الصرف");
        // 
        // lblPaymentNo
        // 
        lblPaymentNo.AutoSize = true;
        lblPaymentNo.Location = new Point(392, 174);
        lblPaymentNo.Name = "lblPaymentNo";
        lblPaymentNo.Size = new Size(114, 24);
        lblPaymentNo.TabIndex = 22;
        lblPaymentNo.Text = "رقم السند:";
        // 
        // txtPaymentNo
        // 
        txtPaymentNo.BackColor = Color.White;
        txtPaymentNo.Location = new Point(54, 200);
        txtPaymentNo.Name = "txtPaymentNo";
        txtPaymentNo.ReadOnly = true;
        txtPaymentNo.Size = new Size(452, 32);
        txtPaymentNo.TabIndex = 8;
        txtPaymentNo.TabStop = false;
        toolTip.SetToolTip(txtPaymentNo, "رقم سند الصرف — إلزامي، قابل للتعديل في وضع الإضافة فقط");
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Location = new Point(1340, 235);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(102, 24);
        lblNotes.TabIndex = 23;
        lblNotes.Text = "ملاحظات:";
        // 
        // txtNotes
        // 
        txtNotes.BackColor = Color.White;
        txtNotes.Location = new Point(54, 261);
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.Size = new Size(1388, 38);
        txtNotes.TabIndex = 9;
        toolTip.SetToolTip(txtNotes, "ملاحظات السند (اختياري)");
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1495, 50);
        lblMode.TabIndex = 0;
        lblMode.Text = "(( سندات صرف الموردين )) — وضع العرض";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // frmCRUDSupplierPaymentsMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1495, 834);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmCRUDSupplierPaymentsMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "سندات صرف الموردين";
        Load += frmCRUDSupplierPaymentsMaster_Load;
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
        gbDocument.ResumeLayout(false);
        gbDocument.PerformLayout();
        tlpSupplierPicker.ResumeLayout(false);
        tlpSupplierPicker.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.GroupBox gbDocument;
    private System.Windows.Forms.Label lblPaymentNo;
    private System.Windows.Forms.TextBox txtPaymentNo;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblSupplier;
    private System.Windows.Forms.Label lblSupplierReq;
    private System.Windows.Forms.TableLayoutPanel tlpSupplierPicker;
    private System.Windows.Forms.TextBox txtSupplierId;
    private System.Windows.Forms.TextBox txtSelectedSupplier;
    private System.Windows.Forms.Button btnPickSupplier;
    private System.Windows.Forms.Label lblPaymentMethod;
    private System.Windows.Forms.ComboBox cmbPaymentMethod;
    private System.Windows.Forms.Label lblCashBox;
    private System.Windows.Forms.Label lblCashBoxReq;
    private System.Windows.Forms.ComboBox cmbCashBox;
    private System.Windows.Forms.CheckBox chkDefaultCashBox;
    private System.Windows.Forms.Label lblAmount;
    private System.Windows.Forms.Label lblAmountReq;
    private System.Windows.Forms.NumericUpDown numAmount;
    private System.Windows.Forms.Label lblAmountValue;
    private System.Windows.Forms.Label lblInvoice;
    private System.Windows.Forms.TextBox txtSelectedInvoice;
    private System.Windows.Forms.Button btnPickInvoice;
    private System.Windows.Forms.Button btnClearInvoice;
    private System.Windows.Forms.Label lblInvoiceDetails;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.TextBox txtNotes;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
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
    private System.Windows.Forms.CheckBox chkOnlyCancelled;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.Label lblEmptyState;
    private System.Windows.Forms.DataGridView dgvMain;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colSupplier;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCashBox;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentMethod;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.ContextMenuStrip cmsRows;
    private System.Windows.Forms.ToolStripMenuItem cmsCancelDocument;
    private System.Windows.Forms.ToolStripSeparator cmsSeparator;
    private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.ToolTip liveTip;
    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
}
