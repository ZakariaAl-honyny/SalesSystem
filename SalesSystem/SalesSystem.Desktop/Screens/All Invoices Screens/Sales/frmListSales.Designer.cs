namespace SalesSystem.Desktop.Screens.Sales.Forms
{
    partial class frmListSales
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            pnlToolbar = new Panel();
            flpToolbar = new FlowLayoutPanel();
            btnAdd = new Button();
            btnView = new Button();
            btnPost = new Button();
            btnCancel = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            pnlFilters = new Panel();
            gbFilter = new GroupBox();
            label1 = new Label();
            cbStatus = new ComboBox();
            label3 = new Label();
            dtpFrom = new DateTimePicker();
            label4 = new Label();
            dtpTo = new DateTimePicker();
            label2 = new Label();
            cbFilterBy = new ComboBox();
            txtFilterValue = new TextBox();
            chkOnlyDue = new CheckBox();
            btnRangeToday = new Button();
            btnRangeMonth = new Button();
            btnRange30 = new Button();
            btnClearFilters = new Button();
            btnToggleFilters = new Button();
            gbSummary = new GroupBox();
            pnlSummary = new Panel();
            flpSummary = new FlowLayoutPanel();
            lblCountCaption = new Label();
            lblRecordsCount = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblPaidCaption = new Label();
            lblTotalPaid = new Label();
            lblDueCaption = new Label();
            lblTotalDue = new Label();
            gbFooter = new GroupBox();
            pnlFooter = new Panel();
            lblHint = new Label();
            gbGrid = new GroupBox();
            pnlGrid = new Panel();
            emptyState = new Label();
            dgvSales = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colInvoiceNo = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colCustomer = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colPaid = new DataGridViewTextBoxColumn();
            colDue = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            ctxMenu = new ContextMenuStrip(components);
            tsmiView = new ToolStripMenuItem();
            tsmiPost = new ToolStripMenuItem();
            tsmiCancel = new ToolStripMenuItem();
            tsSep1 = new ToolStripSeparator();
            tsmiCopyInvoiceNo = new ToolStripMenuItem();
            toolTip1 = new ToolTip(components);
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            gbToolbar.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            pnlFilters.SuspendLayout();
            gbFilter.SuspendLayout();
            gbSummary.SuspendLayout();
            pnlSummary.SuspendLayout();
            flpSummary.SuspendLayout();
            gbFooter.SuspendLayout();
            pnlFooter.SuspendLayout();
            gbGrid.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ctxMenu.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
            pnlHeader.Controls.Add(lblMode);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1584, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Fill;
            lblMode.Font = new Font("Tahoma", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Margin = new Padding(0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1584, 56);
            lblMode.TabIndex = 0;
            lblMode.Text = "(( دليل فواتير البيع )) لائحة الفواتير";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(pnlToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 56);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(6, 4, 6, 4);
            gbToolbar.Size = new Size(1584, 86);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الشاشة";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(170, 220, 170);
            pnlToolbar.Controls.Add(flpToolbar);
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Location = new Point(6, 29);
            pnlToolbar.Margin = new Padding(0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1572, 53);
            pnlToolbar.TabIndex = 1;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(btnAdd);
            flpToolbar.Controls.Add(btnView);
            flpToolbar.Controls.Add(btnPost);
            flpToolbar.Controls.Add(btnCancel);
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Controls.Add(btnClose);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.Location = new Point(0, 0);
            flpToolbar.Margin = new Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(10);
            flpToolbar.Size = new Size(1572, 53);
            flpToolbar.TabIndex = 0;
            flpToolbar.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = Color.FromArgb(13, 110, 253);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(1354, 13);
            btnAdd.MaximumSize = new Size(0, 35);
            btnAdd.MinimumSize = new Size(0, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(12, 0, 12, 0);
            btnAdd.Size = new Size(195, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "➕ فاتورة جديدة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.AutoSize = true;
            btnView.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnView.BackColor = Color.FromArgb(248, 249, 250);
            btnView.Enabled = false;
            btnView.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnView.ForeColor = Color.FromArgb(30, 41, 59);
            btnView.Location = new Point(1142, 13);
            btnView.MaximumSize = new Size(0, 35);
            btnView.MinimumSize = new Size(0, 35);
            btnView.Name = "btnView";
            btnView.Padding = new Padding(12, 0, 12, 0);
            btnView.Size = new Size(206, 35);
            btnView.TabIndex = 1;
            btnView.Text = "👁️ عرض / تعديل";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnPost
            // 
            btnPost.AutoSize = true;
            btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPost.BackColor = Color.FromArgb(25, 135, 84);
            btnPost.Enabled = false;
            btnPost.FlatStyle = FlatStyle.Flat;
            btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(1004, 13);
            btnPost.MaximumSize = new Size(0, 35);
            btnPost.MinimumSize = new Size(0, 35);
            btnPost.Name = "btnPost";
            btnPost.Padding = new Padding(12, 0, 12, 0);
            btnPost.Size = new Size(132, 35);
            btnPost.TabIndex = 2;
            btnPost.Text = "📤 ترحيل";
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            btnCancel.Enabled = false;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(807, 13);
            btnCancel.MaximumSize = new Size(0, 35);
            btnCancel.MinimumSize = new Size(0, 35);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(12, 0, 12, 0);
            btnCancel.Size = new Size(191, 35);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "🚫 إلغاء الفاتورة";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(663, 13);
            btnRefresh.MaximumSize = new Size(0, 35);
            btnRefresh.MinimumSize = new Size(0, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.Size = new Size(138, 35);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "🔄 تحديث";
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
            btnClose.Location = new Point(535, 13);
            btnClose.MaximumSize = new Size(0, 35);
            btnClose.MinimumSize = new Size(0, 35);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(122, 35);
            btnClose.TabIndex = 5;
            btnClose.Text = "🚪 خروج";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
            pnlFilters.Controls.Add(gbFilter);
            pnlFilters.Controls.Add(btnToggleFilters);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(0, 142);
            pnlFilters.Margin = new Padding(0);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(6, 4, 6, 4);
            pnlFilters.Size = new Size(1584, 110);
            pnlFilters.TabIndex = 2;
            // 
            // gbFilter
            // 
            gbFilter.BackColor = Color.FromArgb(170, 220, 170);
            gbFilter.Controls.Add(label1);
            gbFilter.Controls.Add(cbStatus);
            gbFilter.Controls.Add(label3);
            gbFilter.Controls.Add(dtpFrom);
            gbFilter.Controls.Add(label4);
            gbFilter.Controls.Add(dtpTo);
            gbFilter.Controls.Add(label2);
            gbFilter.Controls.Add(cbFilterBy);
            gbFilter.Controls.Add(txtFilterValue);
            gbFilter.Controls.Add(chkOnlyDue);
            gbFilter.Controls.Add(btnRangeToday);
            gbFilter.Controls.Add(btnRangeMonth);
            gbFilter.Controls.Add(btnRange30);
            gbFilter.Controls.Add(btnClearFilters);
            gbFilter.Dock = DockStyle.Fill;
            gbFilter.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbFilter.Location = new Point(146, 4);
            gbFilter.Margin = new Padding(0);
            gbFilter.Name = "gbFilter";
            gbFilter.Padding = new Padding(10);
            gbFilter.Size = new Size(1432, 102);
            gbFilter.TabIndex = 0;
            gbFilter.TabStop = false;
            gbFilter.Text = "بحث وتصفية";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(33, 37, 41);
            label1.Location = new Point(1157, 67);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(72, 24);
            label1.TabIndex = 0;
            label1.Text = "الحالة:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbStatus
            // 
            cbStatus.BackColor = Color.White;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FlatStyle = FlatStyle.Flat;
            cbStatus.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(967, 65);
            cbStatus.Margin = new Padding(0);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(184, 32);
            cbStatus.TabIndex = 1;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(33, 37, 41);
            label3.Location = new Point(699, 34);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(46, 24);
            label3.TabIndex = 2;
            label3.Text = "من:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpFrom
            // 
            dtpFrom.BackColor = Color.White;
            dtpFrom.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(539, 30);
            dtpFrom.Margin = new Padding(0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(154, 32);
            dtpFrom.TabIndex = 3;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(33, 37, 41);
            label4.Location = new Point(479, 34);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.Size = new Size(52, 24);
            label4.TabIndex = 4;
            label4.Text = "إلى:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpTo
            // 
            dtpTo.BackColor = Color.White;
            dtpTo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(319, 30);
            dtpTo.Margin = new Padding(0);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(154, 32);
            dtpTo.TabIndex = 5;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(33, 37, 41);
            label2.Location = new Point(1157, 34);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(95, 24);
            label2.TabIndex = 6;
            label2.Text = "تصفية بـ:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbFilterBy
            // 
            cbFilterBy.BackColor = Color.White;
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FlatStyle = FlatStyle.Flat;
            cbFilterBy.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "لا شيئ", "رقم الفاتورة", "اسم العميل", "الحالة" });
            cbFilterBy.Location = new Point(967, 30);
            cbFilterBy.Margin = new Padding(0);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(184, 32);
            cbFilterBy.TabIndex = 7;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.BackColor = Color.White;
            txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFilterValue.Location = new Point(763, 30);
            txtFilterValue.Margin = new Padding(0);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(200, 32);
            txtFilterValue.TabIndex = 8;
            txtFilterValue.Visible = false;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // chkOnlyDue
            // 
            chkOnlyDue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkOnlyDue.ForeColor = Color.FromArgb(33, 37, 41);
            chkOnlyDue.Location = new Point(803, 69);
            chkOnlyDue.Margin = new Padding(0);
            chkOnlyDue.Name = "chkOnlyDue";
            chkOnlyDue.Size = new Size(160, 28);
            chkOnlyDue.TabIndex = 9;
            chkOnlyDue.Text = "غير المسددة فقط";
            chkOnlyDue.UseVisualStyleBackColor = false;
            chkOnlyDue.CheckedChanged += chkOnlyDue_CheckedChanged;
            // 
            // btnRangeToday
            // 
            btnRangeToday.AutoSize = true;
            btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
            btnRangeToday.FlatStyle = FlatStyle.Flat;
            btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeToday.ForeColor = Color.FromArgb(30, 41, 59);
            btnRangeToday.Location = new Point(679, 65);
            btnRangeToday.MaximumSize = new Size(0, 35);
            btnRangeToday.MinimumSize = new Size(0, 35);
            btnRangeToday.Name = "btnRangeToday";
            btnRangeToday.Padding = new Padding(12, 0, 12, 0);
            btnRangeToday.Size = new Size(121, 35);
            btnRangeToday.TabIndex = 10;
            btnRangeToday.Text = "📅 اليوم";
            btnRangeToday.UseVisualStyleBackColor = false;
            btnRangeToday.Click += btnRangeToday_Click;
            // 
            // btnRangeMonth
            // 
            btnRangeMonth.AutoSize = true;
            btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeMonth.BackColor = Color.FromArgb(248, 249, 250);
            btnRangeMonth.FlatStyle = FlatStyle.Flat;
            btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeMonth.ForeColor = Color.FromArgb(30, 41, 59);
            btnRangeMonth.Location = new Point(326, 65);
            btnRangeMonth.MaximumSize = new Size(0, 35);
            btnRangeMonth.MinimumSize = new Size(0, 35);
            btnRangeMonth.Name = "btnRangeMonth";
            btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
            btnRangeMonth.Size = new Size(172, 35);
            btnRangeMonth.TabIndex = 11;
            btnRangeMonth.Text = "🗓️ هذا الشهر";
            btnRangeMonth.UseVisualStyleBackColor = false;
            btnRangeMonth.Click += btnRangeMonth_Click;
            // 
            // btnRange30
            // 
            btnRange30.AutoSize = true;
            btnRange30.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRange30.BackColor = Color.FromArgb(248, 249, 250);
            btnRange30.FlatStyle = FlatStyle.Flat;
            btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRange30.ForeColor = Color.FromArgb(30, 41, 59);
            btnRange30.Location = new Point(498, 65);
            btnRange30.MaximumSize = new Size(0, 35);
            btnRange30.MinimumSize = new Size(0, 35);
            btnRange30.Name = "btnRange30";
            btnRange30.Padding = new Padding(12, 0, 12, 0);
            btnRange30.Size = new Size(181, 35);
            btnRange30.TabIndex = 12;
            btnRange30.Text = "📆 آخر 30 يوماً";
            btnRange30.UseVisualStyleBackColor = false;
            btnRange30.Click += btnRange30_Click;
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
            btnClearFilters.Location = new Point(13, 38);
            btnClearFilters.MaximumSize = new Size(0, 35);
            btnClearFilters.MinimumSize = new Size(0, 35);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Padding = new Padding(12, 0, 12, 0);
            btnClearFilters.Size = new Size(204, 35);
            btnClearFilters.TabIndex = 13;
            btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
            toolTip1.SetToolTip(btnClearFilters, "مسح كل أدوات التصفية (Esc) — لا يعيد تحميل البيانات");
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
            btnToggleFilters.FlatStyle = FlatStyle.Flat;
            btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnToggleFilters.ForeColor = Color.FromArgb(30, 41, 59);
            btnToggleFilters.Location = new Point(6, 4);
            btnToggleFilters.Name = "btnToggleFilters";
            btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
            btnToggleFilters.Size = new Size(140, 102);
            btnToggleFilters.TabIndex = 13;
            btnToggleFilters.Text = "🔽 إخفاء التصفية";
            btnToggleFilters.UseVisualStyleBackColor = false;
            // 
            // gbSummary
            // 
            gbSummary.BackColor = Color.FromArgb(170, 220, 170);
            gbSummary.Controls.Add(pnlSummary);
            gbSummary.Dock = DockStyle.Bottom;
            gbSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSummary.ForeColor = Color.FromArgb(33, 37, 41);
            gbSummary.Location = new Point(0, 713);
            gbSummary.Name = "gbSummary";
            gbSummary.Padding = new Padding(6, 4, 6, 4);
            gbSummary.Size = new Size(1584, 68);
            gbSummary.TabIndex = 3;
            gbSummary.TabStop = false;
            gbSummary.Text = "ملخص النتائج";
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
            pnlSummary.Controls.Add(flpSummary);
            pnlSummary.Dock = DockStyle.Fill;
            pnlSummary.Location = new Point(6, 29);
            pnlSummary.Margin = new Padding(0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(1572, 35);
            pnlSummary.TabIndex = 3;
            // 
            // flpSummary
            // 
            flpSummary.BackColor = Color.FromArgb(170, 220, 170);
            flpSummary.Controls.Add(lblCountCaption);
            flpSummary.Controls.Add(lblRecordsCount);
            flpSummary.Controls.Add(lblTotalCaption);
            flpSummary.Controls.Add(lblTotalAmount);
            flpSummary.Controls.Add(lblPaidCaption);
            flpSummary.Controls.Add(lblTotalPaid);
            flpSummary.Controls.Add(lblDueCaption);
            flpSummary.Controls.Add(lblTotalDue);
            flpSummary.Dock = DockStyle.Fill;
            flpSummary.Location = new Point(0, 0);
            flpSummary.Margin = new Padding(0);
            flpSummary.Name = "flpSummary";
            flpSummary.Padding = new Padding(10, 8, 10, 8);
            flpSummary.Size = new Size(1572, 35);
            flpSummary.TabIndex = 0;
            flpSummary.WrapContents = false;
            // 
            // lblCountCaption
            // 
            lblCountCaption.AutoSize = true;
            lblCountCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblCountCaption.Location = new Point(1422, 8);
            lblCountCaption.Margin = new Padding(4, 0, 4, 0);
            lblCountCaption.Name = "lblCountCaption";
            lblCountCaption.Size = new Size(126, 24);
            lblCountCaption.TabIndex = 0;
            lblCountCaption.Text = "عدد الفواتير:";
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsCount.ForeColor = Color.FromArgb(33, 37, 41);
            lblRecordsCount.Location = new Point(1391, 8);
            lblRecordsCount.Margin = new Padding(4, 0, 24, 0);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(23, 24);
            lblRecordsCount.TabIndex = 1;
            lblRecordsCount.Text = "0";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalCaption.Location = new Point(1261, 8);
            lblTotalCaption.Margin = new Padding(4, 0, 4, 0);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(102, 24);
            lblTotalCaption.TabIndex = 2;
            lblTotalCaption.Text = "الإجمالي:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAmount.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalAmount.Location = new Point(1198, 8);
            lblTotalAmount.Margin = new Padding(4, 0, 24, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(55, 24);
            lblTotalAmount.TabIndex = 3;
            lblTotalAmount.Text = "0.00";
            // 
            // lblPaidCaption
            // 
            lblPaidCaption.AutoSize = true;
            lblPaidCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblPaidCaption.Location = new Point(1079, 8);
            lblPaidCaption.Margin = new Padding(4, 0, 4, 0);
            lblPaidCaption.Name = "lblPaidCaption";
            lblPaidCaption.Size = new Size(91, 24);
            lblPaidCaption.TabIndex = 4;
            lblPaidCaption.Text = "المدفوع:";
            // 
            // lblTotalPaid
            // 
            lblTotalPaid.AutoSize = true;
            lblTotalPaid.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPaid.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalPaid.Location = new Point(1016, 8);
            lblTotalPaid.Margin = new Padding(4, 0, 24, 0);
            lblTotalPaid.Name = "lblTotalPaid";
            lblTotalPaid.Size = new Size(55, 24);
            lblTotalPaid.TabIndex = 5;
            lblTotalPaid.Text = "0.00";
            // 
            // lblDueCaption
            // 
            lblDueCaption.AutoSize = true;
            lblDueCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblDueCaption.Location = new Point(895, 8);
            lblDueCaption.Margin = new Padding(4, 0, 4, 0);
            lblDueCaption.Name = "lblDueCaption";
            lblDueCaption.Size = new Size(93, 24);
            lblDueCaption.TabIndex = 6;
            lblDueCaption.Text = "المتبقي:";
            // 
            // lblTotalDue
            // 
            lblTotalDue.AutoSize = true;
            lblTotalDue.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDue.ForeColor = Color.FromArgb(33, 37, 41);
            lblTotalDue.Location = new Point(832, 8);
            lblTotalDue.Margin = new Padding(4, 0, 4, 0);
            lblTotalDue.Name = "lblTotalDue";
            lblTotalDue.Size = new Size(55, 24);
            lblTotalDue.TabIndex = 7;
            lblTotalDue.Text = "0.00";
            // 
            // gbFooter
            // 
            gbFooter.BackColor = Color.FromArgb(170, 220, 170);
            gbFooter.Controls.Add(pnlFooter);
            gbFooter.Dock = DockStyle.Bottom;
            gbFooter.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbFooter.ForeColor = Color.FromArgb(33, 37, 41);
            gbFooter.Location = new Point(0, 781);
            gbFooter.Name = "gbFooter";
            gbFooter.Padding = new Padding(6, 4, 6, 4);
            gbFooter.Size = new Size(1584, 80);
            gbFooter.TabIndex = 5;
            gbFooter.TabStop = false;
            gbFooter.Text = "تلميحات الاستخدام";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(170, 220, 170);
            pnlFooter.Controls.Add(lblHint);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(6, 29);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(10, 0, 10, 0);
            pnlFooter.Size = new Size(1572, 47);
            pnlFooter.TabIndex = 5;
            // 
            // lblHint
            // 
            lblHint.Dock = DockStyle.Fill;
            lblHint.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.FromArgb(33, 37, 41);
            lblHint.Location = new Point(10, 0);
            lblHint.Margin = new Padding(0);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(1552, 47);
            lblHint.TabIndex = 0;
            lblHint.Text = "F2 جديد · F3 عرض/تعديل · F4 ترحيل · Delete إلغاء · F5 تحديث · Enter = التالي";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbGrid
            // 
            gbGrid.BackColor = Color.FromArgb(170, 220, 170);
            gbGrid.Controls.Add(pnlGrid);
            gbGrid.Dock = DockStyle.Fill;
            gbGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbGrid.ForeColor = Color.FromArgb(33, 37, 41);
            gbGrid.Location = new Point(0, 252);
            gbGrid.Name = "gbGrid";
            gbGrid.Padding = new Padding(6, 4, 6, 4);
            gbGrid.Size = new Size(1584, 461);
            gbGrid.TabIndex = 4;
            gbGrid.TabStop = false;
            gbGrid.Text = "فواتير البيع";
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
            pnlGrid.Controls.Add(emptyState);
            pnlGrid.Controls.Add(dgvSales);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(6, 29);
            pnlGrid.Margin = new Padding(0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Size = new Size(1572, 428);
            pnlGrid.TabIndex = 4;
            // 
            // emptyState
            // 
            emptyState.BackColor = Color.Transparent;
            emptyState.Dock = DockStyle.Fill;
            emptyState.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            emptyState.ForeColor = Color.FromArgb(33, 37, 41);
            emptyState.Location = new Point(0, 0);
            emptyState.Margin = new Padding(0);
            emptyState.Name = "emptyState";
            emptyState.Size = new Size(1572, 428);
            emptyState.TabIndex = 1;
            emptyState.Text = "لا توجد فواتير مطابقة للمعايير الحالية";
            emptyState.TextAlign = ContentAlignment.MiddleCenter;
            emptyState.Visible = false;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
            dgvSales.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvSales.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSales.ColumnHeadersHeight = 45;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colId, colInvoiceNo, colDate, colCustomer, colTotal, colPaid, colDue, colStatus, colNotes });
            dgvSales.ContextMenuStrip = ctxMenu;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvSales.DefaultCellStyle = dataGridViewCellStyle4;
            dgvSales.Dock = DockStyle.Fill;
            dgvSales.EnableHeadersVisualStyles = false;
            dgvSales.GridColor = Color.FromArgb(205, 225, 205);
            dgvSales.Location = new Point(0, 0);
            dgvSales.Margin = new Padding(0);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.RowHeadersWidth = 51;
            dgvSales.RowTemplate.Height = 32;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(1572, 428);
            dgvSales.TabIndex = 0;
            dgvSales.TabStop = false;
            dgvSales.CellFormatting += dgvSales_CellFormatting;
            dgvSales.SelectionChanged += dgvSales_SelectionChanged;
            dgvSales.DoubleClick += dgvSales_DoubleClick;
            // 
            // colId
            // 
            colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colId.DefaultCellStyle = dataGridViewCellStyle3;
            colId.FillWeight = 5F;
            colId.HeaderText = "الرقم";
            colId.MinimumWidth = 55;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvoiceNo
            // 
            colInvoiceNo.FillWeight = 8F;
            colInvoiceNo.HeaderText = "رقم الفاتورة";
            colInvoiceNo.MinimumWidth = 80;
            colInvoiceNo.Name = "colInvoiceNo";
            colInvoiceNo.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.FillWeight = 10F;
            colDate.HeaderText = "التاريخ";
            colDate.MinimumWidth = 90;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colCustomer
            // 
            colCustomer.FillWeight = 22F;
            colCustomer.HeaderText = "العميل";
            colCustomer.MinimumWidth = 140;
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.FillWeight = 12F;
            colTotal.HeaderText = "الإجمالي";
            colTotal.MinimumWidth = 100;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaid
            // 
            colPaid.FillWeight = 12F;
            colPaid.HeaderText = "المدفوع";
            colPaid.MinimumWidth = 100;
            colPaid.Name = "colPaid";
            colPaid.ReadOnly = true;
            colPaid.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDue
            // 
            colDue.FillWeight = 12F;
            colDue.HeaderText = "المتبقي";
            colDue.MinimumWidth = 100;
            colDue.Name = "colDue";
            colDue.ReadOnly = true;
            colDue.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 8F;
            colStatus.HeaderText = "الحالة";
            colStatus.MinimumWidth = 80;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colNotes
            // 
            colNotes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNotes.FillWeight = 16F;
            colNotes.HeaderText = "ملاحظات";
            colNotes.MinimumWidth = 120;
            colNotes.Name = "colNotes";
            colNotes.ReadOnly = true;
            colNotes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ctxMenu
            // 
            ctxMenu.ImageScalingSize = new Size(24, 24);
            ctxMenu.Items.AddRange(new ToolStripItem[] { tsmiView, tsmiPost, tsmiCancel, tsSep1, tsmiCopyInvoiceNo });
            ctxMenu.Name = "ctxMenu";
            ctxMenu.RightToLeft = RightToLeft.Yes;
            ctxMenu.Size = new Size(272, 138);
            ctxMenu.Opening += ctxMenu_Opening;
            // 
            // tsmiView
            // 
            tsmiView.Name = "tsmiView";
            tsmiView.ShortcutKeyDisplayString = "F3";
            tsmiView.Size = new Size(271, 32);
            tsmiView.Text = "👁️ عرض / تعديل";
            tsmiView.Click += tsmiView_Click;
            // 
            // tsmiPost
            // 
            tsmiPost.Name = "tsmiPost";
            tsmiPost.ShortcutKeyDisplayString = "F4";
            tsmiPost.Size = new Size(271, 32);
            tsmiPost.Text = "📤 ترحيل";
            tsmiPost.Click += tsmiPost_Click;
            // 
            // tsmiCancel
            // 
            tsmiCancel.Name = "tsmiCancel";
            tsmiCancel.ShortcutKeyDisplayString = "Delete";
            tsmiCancel.Size = new Size(271, 32);
            tsmiCancel.Text = "🚫 إلغاء الفاتورة";
            tsmiCancel.Click += tsmiCancel_Click;
            // 
            // tsSep1
            // 
            tsSep1.Name = "tsSep1";
            tsSep1.Size = new Size(268, 6);
            // 
            // tsmiCopyInvoiceNo
            // 
            tsmiCopyInvoiceNo.Name = "tsmiCopyInvoiceNo";
            tsmiCopyInvoiceNo.Size = new Size(271, 32);
            tsmiCopyInvoiceNo.Text = "📋 نسخ رقم الفاتورة";
            tsmiCopyInvoiceNo.Click += tsmiCopyInvoiceNo_Click;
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
            tlpRoot.Size = new Size(1584, 861);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(gbGrid);
            pnlContent.Controls.Add(gbSummary);
            pnlContent.Controls.Add(gbFooter);
            pnlContent.Controls.Add(pnlFilters);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1584, 861);
            pnlContent.TabIndex = 0;
            // 
            // frmListSales
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(1584, 861);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MinimumSize = new Size(1200, 700);
            Name = "frmListSales";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "دليل فواتير البيع";
            Load += frmListSales_Load;
            pnlHeader.ResumeLayout(false);
            gbToolbar.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            pnlFilters.ResumeLayout(false);
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            gbSummary.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            flpSummary.ResumeLayout(false);
            flpSummary.PerformLayout();
            gbFooter.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            gbGrid.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ctxMenu.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnPost;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.CheckBox chkOnlyDue;
        private System.Windows.Forms.Button btnRangeToday;
        private System.Windows.Forms.Button btnRangeMonth;
        private System.Windows.Forms.Button btnRange30;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnToggleFilters;
        private System.Windows.Forms.GroupBox gbSummary;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.FlowLayoutPanel flpSummary;
        private System.Windows.Forms.Label lblCountCaption;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblPaidCaption;
        private System.Windows.Forms.Label lblTotalPaid;
        private System.Windows.Forms.Label lblDueCaption;
        private System.Windows.Forms.Label lblTotalDue;
        private System.Windows.Forms.GroupBox gbFooter;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox gbGrid;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.Label emptyState;
        private System.Windows.Forms.ContextMenuStrip ctxMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmiView;
        private System.Windows.Forms.ToolStripMenuItem tsmiPost;
        private System.Windows.Forms.ToolStripMenuItem tsmiCancel;
        private System.Windows.Forms.ToolStripSeparator tsSep1;
        private System.Windows.Forms.ToolStripMenuItem tsmiCopyInvoiceNo;
        private System.Windows.Forms.ToolTip toolTip1;
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
    }
}
