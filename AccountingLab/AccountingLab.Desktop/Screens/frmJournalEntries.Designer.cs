#nullable enable
namespace AccountingLab.Desktop.Screens;

partial class frmJournalEntries
{
    private System.ComponentModel.IContainer? components = null;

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
        this.lblTitle = new Label();
        this.pnlFilter = new Panel();
        this.gbFilter = new GroupBox();
        this.lblSearch = new Label();
        this.txtSearch = new TextBox();
        this.lblStatusFilter = new Label();
        this.cmbStatus = new ComboBox();
        this.lblFrom = new Label();
        this.dtpFrom = new DateTimePicker();
        this.lblTo = new Label();
        this.dtpTo = new DateTimePicker();
        this.btnRefresh = new Button();
        this.dgvEntries = new DataGridView();
        this.colEntryNumber = new DataGridViewTextBoxColumn();
        this.colEntryDate = new DataGridViewTextBoxColumn();
        this.colDescription = new DataGridViewTextBoxColumn();
        this.colEntryType = new DataGridViewTextBoxColumn();
        this.colStatus = new DataGridViewTextBoxColumn();
        this.colTotalDebit = new DataGridViewTextBoxColumn();
        this.colTotalCredit = new DataGridViewTextBoxColumn();
        this.pnlEditor = new Panel();
        this.gbEntry = new GroupBox();
        this.lblEntryNumber = new Label();
        this.txtEntryNumber = new TextBox();
        this.lblEntryDate = new Label();
        this.dtpEntryDate = new DateTimePicker();
        this.lblDescription = new Label();
        this.txtDescription = new TextBox();
        this.lblEntryType = new Label();
        this.cmbEntryType = new ComboBox();
        this.lblStatus = new Label();
        this.dgvLines = new DataGridView();
        this.colAccount = new DataGridViewComboBoxColumn();
        this.colLineDescription = new DataGridViewTextBoxColumn();
        this.colDebit = new DataGridViewTextBoxColumn();
        this.colCredit = new DataGridViewTextBoxColumn();
        this.lblTotalDebit = new Label();
        this.lblTotalCredit = new Label();
        this.lblBalance = new Label();
        this.btnNew = new Button();
        this.btnSave = new Button();
        this.btnPost = new Button();
        this.btnCancel = new Button();
        this.btnDelete = new Button();
        this.btnRefreshList = new Button();
        this.pnlFilter.SuspendLayout();
        this.gbFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).BeginInit();
        this.pnlEditor.SuspendLayout();
        this.gbEntry.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.FromArgb(14, 110, 90);
        this.lblTitle.Dock = DockStyle.Top;
        this.lblTitle.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.White;
        this.lblTitle.Location = new Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(1280, 36);
        this.lblTitle.TabIndex = 3;
        this.lblTitle.Text = "القيود اليومية";
        this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        //
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.gbFilter);
        this.pnlFilter.Dock = DockStyle.Top;
        this.pnlFilter.Location = new Point(0, 36);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Padding = new Padding(8, 4, 8, 4);
        this.pnlFilter.Size = new Size(1280, 84);
        this.pnlFilter.TabIndex = 2;
        //
        // gbFilter
        //
        this.gbFilter.Controls.Add(this.btnRefresh);
        this.gbFilter.Controls.Add(this.dtpTo);
        this.gbFilter.Controls.Add(this.lblTo);
        this.gbFilter.Controls.Add(this.dtpFrom);
        this.gbFilter.Controls.Add(this.lblFrom);
        this.gbFilter.Controls.Add(this.cmbStatus);
        this.gbFilter.Controls.Add(this.lblStatusFilter);
        this.gbFilter.Controls.Add(this.txtSearch);
        this.gbFilter.Controls.Add(this.lblSearch);
        this.gbFilter.Dock = DockStyle.Fill;
        this.gbFilter.Location = new Point(8, 4);
        this.gbFilter.Name = "gbFilter";
        this.gbFilter.Size = new Size(1264, 76);
        this.gbFilter.TabIndex = 0;
        this.gbFilter.TabStop = false;
        this.gbFilter.Text = "بحث وتصفية";
        //
        // lblSearch
        //
        this.lblSearch.Location = new Point(10, 30);
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Size = new Size(56, 24);
        this.lblSearch.TabIndex = 1;
        this.lblSearch.Text = "بحث:";
        this.lblSearch.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtSearch
        //
        this.txtSearch.Location = new Point(70, 28);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.Size = new Size(230, 27);
        this.txtSearch.TabIndex = 2;
        this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);
        //
        // lblStatusFilter
        //
        this.lblStatusFilter.Location = new Point(316, 30);
        this.lblStatusFilter.Name = "lblStatusFilter";
        this.lblStatusFilter.Size = new Size(60, 24);
        this.lblStatusFilter.TabIndex = 3;
        this.lblStatusFilter.Text = "الحالة:";
        this.lblStatusFilter.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cmbStatus
        //
        this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbStatus.FormattingEnabled = true;
        this.cmbStatus.Items.AddRange(new object[] {
            "الكل",
            "مسودة",
            "مرحّل",
            "ملغى"});
        this.cmbStatus.Location = new Point(380, 28);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new Size(130, 28);
        this.cmbStatus.TabIndex = 4;
        this.cmbStatus.SelectedIndex = 0;
        this.cmbStatus.SelectedIndexChanged += new EventHandler(this.cmbStatus_SelectedIndexChanged);
        //
        // lblFrom
        //
        this.lblFrom.Location = new Point(528, 30);
        this.lblFrom.Name = "lblFrom";
        this.lblFrom.Size = new Size(40, 24);
        this.lblFrom.TabIndex = 5;
        this.lblFrom.Text = "من:";
        this.lblFrom.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpFrom
        //
        this.dtpFrom.CustomFormat = "yyyy/MM/dd";
        this.dtpFrom.Format = DateTimePickerFormat.Custom;
        this.dtpFrom.Location = new Point(572, 28);
        this.dtpFrom.Name = "dtpFrom";
        this.dtpFrom.Size = new Size(120, 27);
        this.dtpFrom.TabIndex = 6;
        this.dtpFrom.ValueChanged += new EventHandler(this.dtpFrom_ValueChanged);
        //
        // lblTo
        //
        this.lblTo.Location = new Point(708, 30);
        this.lblTo.Name = "lblTo";
        this.lblTo.Size = new Size(40, 24);
        this.lblTo.TabIndex = 7;
        this.lblTo.Text = "إلى:";
        this.lblTo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpTo
        //
        this.dtpTo.CustomFormat = "yyyy/MM/dd";
        this.dtpTo.Format = DateTimePickerFormat.Custom;
        this.dtpTo.Location = new Point(752, 28);
        this.dtpTo.Name = "dtpTo";
        this.dtpTo.Size = new Size(120, 27);
        this.dtpTo.TabIndex = 8;
        this.dtpTo.ValueChanged += new EventHandler(this.dtpTo_ValueChanged);
        //
        // btnRefresh
        //
        this.btnRefresh.Location = new Point(892, 26);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new Size(110, 30);
        this.btnRefresh.TabIndex = 9;
        this.btnRefresh.Text = "تحديث";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
        //
        // dgvEntries
        //
        this.dgvEntries.AllowUserToAddRows = false;
        this.dgvEntries.AllowUserToDeleteRows = false;
        this.dgvEntries.AllowUserToResizeRows = false;
        this.dgvEntries.AutoGenerateColumns = false;
        this.dgvEntries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvEntries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvEntries.Columns.AddRange(new DataGridViewColumn[] {
            this.colEntryNumber,
            this.colEntryDate,
            this.colDescription,
            this.colEntryType,
            this.colStatus,
            this.colTotalDebit,
            this.colTotalCredit});
        this.dgvEntries.Dock = DockStyle.Fill;
        this.dgvEntries.Location = new Point(0, 120);
        this.dgvEntries.MultiSelect = false;
        this.dgvEntries.Name = "dgvEntries";
        this.dgvEntries.ReadOnly = true;
        this.dgvEntries.RowHeadersVisible = false;
        this.dgvEntries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvEntries.Size = new Size(1280, 324);
        this.dgvEntries.TabIndex = 1;
        this.dgvEntries.SelectionChanged += new EventHandler(this.dgvEntries_SelectionChanged);
        //
        // colEntryNumber
        //
        this.colEntryNumber.DataPropertyName = "EntryNumber";
        this.colEntryNumber.FillWeight = 60F;
        this.colEntryNumber.HeaderText = "رقم القيد";
        this.colEntryNumber.MinimumWidth = 90;
        this.colEntryNumber.Name = "colEntryNumber";
        this.colEntryNumber.ReadOnly = true;
        this.colEntryNumber.Width = 110;
        //
        // colEntryDate
        //
        this.colEntryDate.DataPropertyName = "EntryDate";
        this.colEntryDate.FillWeight = 55F;
        this.colEntryDate.HeaderText = "التاريخ";
        this.colEntryDate.MinimumWidth = 90;
        this.colEntryDate.Name = "colEntryDate";
        this.colEntryDate.ReadOnly = true;
        this.colEntryDate.Width = 100;
        //
        // colDescription
        //
        this.colDescription.DataPropertyName = "Description";
        this.colDescription.FillWeight = 140F;
        this.colDescription.HeaderText = "الوصف";
        this.colDescription.MinimumWidth = 180;
        this.colDescription.Name = "colDescription";
        this.colDescription.ReadOnly = true;
        this.colDescription.Width = 260;
        //
        // colEntryType
        //
        this.colEntryType.DataPropertyName = "EntryType";
        this.colEntryType.FillWeight = 50F;
        this.colEntryType.HeaderText = "النوع";
        this.colEntryType.MinimumWidth = 80;
        this.colEntryType.Name = "colEntryType";
        this.colEntryType.ReadOnly = true;
        this.colEntryType.Width = 90;
        //
        // colStatus
        //
        this.colStatus.DataPropertyName = "Status";
        this.colStatus.FillWeight = 55F;
        this.colStatus.HeaderText = "الحالة";
        this.colStatus.MinimumWidth = 80;
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        this.colStatus.Width = 95;
        //
        // colTotalDebit
        //
        this.colTotalDebit.DataPropertyName = "TotalDebit";
        this.colTotalDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colTotalDebit.DefaultCellStyle.Format = "N2";
        this.colTotalDebit.FillWeight = 70F;
        this.colTotalDebit.HeaderText = "المدين";
        this.colTotalDebit.MinimumWidth = 100;
        this.colTotalDebit.Name = "colTotalDebit";
        this.colTotalDebit.ReadOnly = true;
        this.colTotalDebit.Width = 120;
        //
        // colTotalCredit
        //
        this.colTotalCredit.DataPropertyName = "TotalCredit";
        this.colTotalCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colTotalCredit.DefaultCellStyle.Format = "N2";
        this.colTotalCredit.FillWeight = 70F;
        this.colTotalCredit.HeaderText = "الدائن";
        this.colTotalCredit.MinimumWidth = 100;
        this.colTotalCredit.Name = "colTotalCredit";
        this.colTotalCredit.ReadOnly = true;
        this.colTotalCredit.Width = 120;
        //
        // pnlEditor
        //
        this.pnlEditor.Controls.Add(this.gbEntry);
        this.pnlEditor.Dock = DockStyle.Bottom;
        this.pnlEditor.Location = new Point(0, 444);
        this.pnlEditor.Name = "pnlEditor";
        this.pnlEditor.Padding = new Padding(8, 4, 8, 6);
        this.pnlEditor.Size = new Size(1280, 336);
        this.pnlEditor.TabIndex = 0;
        //
        // gbEntry
        //
        this.gbEntry.Controls.Add(this.lblEntryNumber);
        this.gbEntry.Controls.Add(this.txtEntryNumber);
        this.gbEntry.Controls.Add(this.lblEntryDate);
        this.gbEntry.Controls.Add(this.dtpEntryDate);
        this.gbEntry.Controls.Add(this.lblDescription);
        this.gbEntry.Controls.Add(this.txtDescription);
        this.gbEntry.Controls.Add(this.lblEntryType);
        this.gbEntry.Controls.Add(this.cmbEntryType);
        this.gbEntry.Controls.Add(this.lblStatus);
        this.gbEntry.Controls.Add(this.dgvLines);
        this.gbEntry.Controls.Add(this.lblTotalDebit);
        this.gbEntry.Controls.Add(this.lblTotalCredit);
        this.gbEntry.Controls.Add(this.lblBalance);
        this.gbEntry.Controls.Add(this.btnNew);
        this.gbEntry.Controls.Add(this.btnSave);
        this.gbEntry.Controls.Add(this.btnPost);
        this.gbEntry.Controls.Add(this.btnCancel);
        this.gbEntry.Controls.Add(this.btnDelete);
        this.gbEntry.Controls.Add(this.btnRefreshList);
        this.gbEntry.Dock = DockStyle.Fill;
        this.gbEntry.Location = new Point(8, 4);
        this.gbEntry.Name = "gbEntry";
        this.gbEntry.Size = new Size(1264, 326);
        this.gbEntry.TabIndex = 0;
        this.gbEntry.TabStop = false;
        this.gbEntry.Text = "بيانات القيد";
        //
        // lblEntryNumber
        //
        this.lblEntryNumber.Location = new Point(10, 26);
        this.lblEntryNumber.Name = "lblEntryNumber";
        this.lblEntryNumber.Size = new Size(76, 24);
        this.lblEntryNumber.TabIndex = 0;
        this.lblEntryNumber.Text = "رقم القيد:";
        this.lblEntryNumber.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtEntryNumber
        //
        this.txtEntryNumber.BackColor = SystemColors.Control;
        this.txtEntryNumber.Location = new Point(90, 25);
        this.txtEntryNumber.Name = "txtEntryNumber";
        this.txtEntryNumber.ReadOnly = true;
        this.txtEntryNumber.Size = new Size(130, 27);
        this.txtEntryNumber.TabIndex = 1;
        this.txtEntryNumber.TabStop = false;
        this.txtEntryNumber.Text = "(تلقائي)";
        //
        // lblEntryDate
        //
        this.lblEntryDate.Location = new Point(230, 26);
        this.lblEntryDate.Name = "lblEntryDate";
        this.lblEntryDate.Size = new Size(54, 24);
        this.lblEntryDate.TabIndex = 2;
        this.lblEntryDate.Text = "التاريخ:";
        this.lblEntryDate.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpEntryDate
        //
        this.dtpEntryDate.CustomFormat = "yyyy/MM/dd";
        this.dtpEntryDate.Format = DateTimePickerFormat.Custom;
        this.dtpEntryDate.Location = new Point(288, 25);
        this.dtpEntryDate.Name = "dtpEntryDate";
        this.dtpEntryDate.Size = new Size(118, 27);
        this.dtpEntryDate.TabIndex = 3;
        //
        // lblDescription
        //
        this.lblDescription.Location = new Point(416, 26);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new Size(54, 24);
        this.lblDescription.TabIndex = 4;
        this.lblDescription.Text = "الوصف:";
        this.lblDescription.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtDescription
        //
        this.txtDescription.Location = new Point(474, 25);
        this.txtDescription.MaxLength = 500;
        this.txtDescription.Name = "txtDescription";
        this.txtDescription.Size = new Size(400, 27);
        this.txtDescription.TabIndex = 5;
        //
        // lblEntryType
        //
        this.lblEntryType.Location = new Point(884, 26);
        this.lblEntryType.Name = "lblEntryType";
        this.lblEntryType.Size = new Size(48, 24);
        this.lblEntryType.TabIndex = 6;
        this.lblEntryType.Text = "النوع:";
        this.lblEntryType.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cmbEntryType
        //
        this.cmbEntryType.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbEntryType.FormattingEnabled = true;
        this.cmbEntryType.Items.AddRange(new object[] {
            "يدوي",
            "افتتاحي"});
        this.cmbEntryType.Location = new Point(936, 25);
        this.cmbEntryType.Name = "cmbEntryType";
        this.cmbEntryType.Size = new Size(110, 28);
        this.cmbEntryType.TabIndex = 7;
        this.cmbEntryType.SelectedIndex = 0;
        //
        // lblStatus
        //
        this.lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        this.lblStatus.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblStatus.Location = new Point(1058, 26);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(186, 24);
        this.lblStatus.TabIndex = 8;
        this.lblStatus.Text = "—";
        this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // dgvLines
        //
        this.dgvLines.AllowUserToAddRows = true;
        this.dgvLines.AllowUserToDeleteRows = true;
        this.dgvLines.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvLines.AutoGenerateColumns = false;
        this.dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        this.dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvLines.Columns.AddRange(new DataGridViewColumn[] {
            this.colAccount,
            this.colLineDescription,
            this.colDebit,
            this.colCredit});
        this.dgvLines.EditMode = DataGridViewEditMode.EditOnEnter;
        this.dgvLines.Location = new Point(10, 60);
        this.dgvLines.MultiSelect = false;
        this.dgvLines.Name = "dgvLines";
        this.dgvLines.RowHeadersWidth = 30;
        this.dgvLines.SelectionMode = DataGridViewSelectionMode.CellSelect;
        this.dgvLines.Size = new Size(1240, 160);
        this.dgvLines.TabIndex = 9;
        this.dgvLines.CellEndEdit += new DataGridViewCellEventHandler(this.dgvLines_CellEndEdit);
        this.dgvLines.CellValueChanged += new DataGridViewCellEventHandler(this.dgvLines_CellValueChanged);
        this.dgvLines.RowsRemoved += new DataGridViewRowsRemovedEventHandler(this.dgvLines_RowsRemoved);
        this.dgvLines.UserAddedRow += new DataGridViewRowEventHandler(this.dgvLines_UserAddedRow);
        this.dgvLines.UserDeletedRow += new DataGridViewRowEventHandler(this.dgvLines_UserDeletedRow);
        //
        // colAccount
        //
        this.colAccount.DisplayMember = "DisplayName";
        this.colAccount.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
        this.colAccount.DisplayStyleForCurrentCellOnly = false;
        this.colAccount.FillWeight = 200F;
        this.colAccount.HeaderText = "الحساب";
        this.colAccount.MinimumWidth = 240;
        this.colAccount.Name = "colAccount";
        this.colAccount.ValueMember = "Id";
        this.colAccount.Width = 360;
        //
        // colLineDescription
        //
        this.colLineDescription.FillWeight = 260F;
        this.colLineDescription.HeaderText = "الوصف";
        this.colLineDescription.MinimumWidth = 150;
        this.colLineDescription.Name = "colLineDescription";
        this.colLineDescription.Width = 300;
        //
        // colDebit
        //
        this.colDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colDebit.FillWeight = 110F;
        this.colDebit.HeaderText = "مدين";
        this.colDebit.MinimumWidth = 90;
        this.colDebit.Name = "colDebit";
        this.colDebit.Width = 130;
        //
        // colCredit
        //
        this.colCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colCredit.FillWeight = 110F;
        this.colCredit.HeaderText = "دائن";
        this.colCredit.MinimumWidth = 90;
        this.colCredit.Name = "colCredit";
        this.colCredit.Width = 130;
        //
        // lblTotalDebit
        //
        this.lblTotalDebit.Location = new Point(10, 228);
        this.lblTotalDebit.Name = "lblTotalDebit";
        this.lblTotalDebit.Size = new Size(180, 24);
        this.lblTotalDebit.TabIndex = 10;
        this.lblTotalDebit.Text = "إجمالي المدين: 0.00";
        this.lblTotalDebit.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblTotalCredit
        //
        this.lblTotalCredit.Location = new Point(198, 228);
        this.lblTotalCredit.Name = "lblTotalCredit";
        this.lblTotalCredit.Size = new Size(180, 24);
        this.lblTotalCredit.TabIndex = 11;
        this.lblTotalCredit.Text = "إجمالي الدائن: 0.00";
        this.lblTotalCredit.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblBalance
        //
        this.lblBalance.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        this.lblBalance.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblBalance.Location = new Point(392, 228);
        this.lblBalance.Name = "lblBalance";
        this.lblBalance.Size = new Size(260, 24);
        this.lblBalance.TabIndex = 12;
        this.lblBalance.Text = "الحالة: —";
        this.lblBalance.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnNew
        //
        this.btnNew.Location = new Point(10, 262);
        this.btnNew.Name = "btnNew";
        this.btnNew.Size = new Size(120, 32);
        this.btnNew.TabIndex = 13;
        this.btnNew.Text = "جديد (F2)";
        this.btnNew.UseVisualStyleBackColor = true;
        this.btnNew.Click += new EventHandler(this.btnNew_Click);
        //
        // btnSave
        //
        this.btnSave.Location = new Point(138, 262);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new Size(120, 32);
        this.btnSave.TabIndex = 14;
        this.btnSave.Text = "حفظ مسودة";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new EventHandler(this.btnSave_Click);
        //
        // btnPost
        //
        this.btnPost.Location = new Point(266, 262);
        this.btnPost.Name = "btnPost";
        this.btnPost.Size = new Size(120, 32);
        this.btnPost.TabIndex = 15;
        this.btnPost.Text = "ترحيل (F4)";
        this.btnPost.UseVisualStyleBackColor = true;
        this.btnPost.Click += new EventHandler(this.btnPost_Click);
        //
        // btnCancel
        //
        this.btnCancel.Location = new Point(394, 262);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(180, 32);
        this.btnCancel.TabIndex = 16;
        this.btnCancel.Text = "إلغاء القيد (قيد عكسي)";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
        //
        // btnDelete
        //
        this.btnDelete.Location = new Point(582, 262);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new Size(150, 32);
        this.btnDelete.TabIndex = 17;
        this.btnDelete.Text = "حذف المسودة";
        this.btnDelete.UseVisualStyleBackColor = true;
        this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
        //
        // btnRefreshList
        //
        this.btnRefreshList.Location = new Point(740, 262);
        this.btnRefreshList.Name = "btnRefreshList";
        this.btnRefreshList.Size = new Size(140, 32);
        this.btnRefreshList.TabIndex = 18;
        this.btnRefreshList.Text = "تحديث القائمة";
        this.btnRefreshList.UseVisualStyleBackColor = true;
        this.btnRefreshList.Click += new EventHandler(this.btnRefreshList_Click);
        //
        // frmJournalEntries
        //
        this.ClientSize = new Size(1280, 780);
        this.Controls.Add(this.dgvEntries);
        this.Controls.Add(this.pnlEditor);
        this.Controls.Add(this.pnlFilter);
        this.Controls.Add(this.lblTitle);
        this.Font = new Font("Tahoma", 10F);
        this.KeyPreview = true;
        this.MinimumSize = new Size(1024, 700);
        this.Name = "frmJournalEntries";
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "القيود اليومية";
        this.Load += new EventHandler(this.frmJournalEntries_Load);
        this.KeyDown += new KeyEventHandler(this.frmJournalEntries_KeyDown);
        this.AutoScaleMode = AutoScaleMode.None;
        this.pnlFilter.ResumeLayout(false);
        this.gbFilter.ResumeLayout(false);
        this.gbFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).EndInit();
        this.pnlEditor.ResumeLayout(false);
        this.gbEntry.ResumeLayout(false);
        this.gbEntry.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private Label lblTitle = null!;
    private Panel pnlFilter = null!;
    private GroupBox gbFilter = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblStatusFilter = null!;
    private ComboBox cmbStatus = null!;
    private Label lblFrom = null!;
    private DateTimePicker dtpFrom = null!;
    private Label lblTo = null!;
    private DateTimePicker dtpTo = null!;
    private Button btnRefresh = null!;
    private DataGridView dgvEntries = null!;
    private DataGridViewTextBoxColumn colEntryNumber = null!;
    private DataGridViewTextBoxColumn colEntryDate = null!;
    private DataGridViewTextBoxColumn colDescription = null!;
    private DataGridViewTextBoxColumn colEntryType = null!;
    private DataGridViewTextBoxColumn colStatus = null!;
    private DataGridViewTextBoxColumn colTotalDebit = null!;
    private DataGridViewTextBoxColumn colTotalCredit = null!;
    private Panel pnlEditor = null!;
    private GroupBox gbEntry = null!;
    private Label lblEntryNumber = null!;
    private TextBox txtEntryNumber = null!;
    private Label lblEntryDate = null!;
    private DateTimePicker dtpEntryDate = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private Label lblEntryType = null!;
    private ComboBox cmbEntryType = null!;
    private Label lblStatus = null!;
    private DataGridView dgvLines = null!;
    private DataGridViewComboBoxColumn colAccount = null!;
    private DataGridViewTextBoxColumn colLineDescription = null!;
    private DataGridViewTextBoxColumn colDebit = null!;
    private DataGridViewTextBoxColumn colCredit = null!;
    private Label lblTotalDebit = null!;
    private Label lblTotalCredit = null!;
    private Label lblBalance = null!;
    private Button btnNew = null!;
    private Button btnSave = null!;
    private Button btnPost = null!;
    private Button btnCancel = null!;
    private Button btnDelete = null!;
    private Button btnRefreshList = null!;
}
