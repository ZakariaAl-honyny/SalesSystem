namespace SalesSystem.Desktop.Screens.Inventory.Forms
{
    partial class frmListInventoryAdjustments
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            contextMenuStrip = new ContextMenuStrip(components);
            tsmiView = new ToolStripMenuItem();
            tsmiPost = new ToolStripMenuItem();
            tsmiCancelDraft = new ToolStripMenuItem();
            tsmiCancel = new ToolStripMenuItem();
            dgvAdjustments = new DataGridView();
            pnlHeader = new Panel();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            flpToolbar = new FlowLayoutPanel();
            btnAdd = new Button();
            btnView = new Button();
            btnPost = new Button();
            btnCancelDraft = new Button();
            btnCancelAdjustment = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            pnlFilters = new Panel();
            gbFilter = new GroupBox();
            txtFilterValue = new TextBox();
            label4 = new Label();
            dtpTo = new DateTimePicker();
            label3 = new Label();
            dtpFrom = new DateTimePicker();
            label1 = new Label();
            cbStatus = new ComboBox();
            btnRangeMonth = new Button();
            btnRange30 = new Button();
            btnRangeToday = new Button();
            chkIncludeCancelled = new CheckBox();
            chkOnlyCancelled = new CheckBox();
            btnClearFilters = new Button();
            btnToggleFilters = new Button();
            pnlGrid = new GroupBox();
            lblEmpty = new Label();
            pnlSummary = new GroupBox();
            lblSummary = new Label();
            lblRecordsCount = new Label();
            toolTip1 = new ToolTip(components);
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            contextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdjustments).BeginInit();
            pnlHeader.SuspendLayout();
            gbToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            pnlFilters.SuspendLayout();
            gbFilter.SuspendLayout();
            pnlGrid.SuspendLayout();
            pnlSummary.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Font = new Font("Tahoma", 10F);
            contextMenuStrip.ImageScalingSize = new Size(24, 24);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { tsmiView, tsmiPost, tsmiCancelDraft, tsmiCancel });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.RightToLeft = RightToLeft.Yes;
            contextMenuStrip.Size = new Size(229, 124);
            contextMenuStrip.Opening += contextMenuStrip_Opening;
            // 
            // tsmiView
            // 
            tsmiView.Name = "tsmiView";
            tsmiView.Size = new Size(228, 30);
            tsmiView.Text = "👁️ عرض التفاصيل";
            tsmiView.Click += tsmiView_Click;
            // 
            // tsmiPost
            // 
            tsmiPost.Name = "tsmiPost";
            tsmiPost.Size = new Size(228, 30);
            tsmiPost.Text = "📤 ترحيل";
            tsmiPost.Click += tsmiPost_Click;
            // 
            // tsmiCancelDraft
            // 
            tsmiCancelDraft.Name = "tsmiCancelDraft";
            tsmiCancelDraft.Size = new Size(228, 30);
            tsmiCancelDraft.Text = "🚫 إلغاء المسودة";
            tsmiCancelDraft.Click += tsmiCancelDraft_Click;
            // 
            // tsmiCancel
            // 
            tsmiCancel.Name = "tsmiCancel";
            tsmiCancel.Size = new Size(228, 30);
            tsmiCancel.Text = "↩️ إلغاء الترحيل";
            tsmiCancel.Click += tsmiCancel_Click;
            // 
            // dgvAdjustments
            // 
            dgvAdjustments.AllowUserToAddRows = false;
            dgvAdjustments.AllowUserToDeleteRows = false;
            dgvAdjustments.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
            dgvAdjustments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAdjustments.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvAdjustments.BorderStyle = BorderStyle.None;
            dgvAdjustments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAdjustments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAdjustments.ColumnHeadersHeight = 45;
            dgvAdjustments.ContextMenuStrip = contextMenuStrip;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAdjustments.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAdjustments.Dock = DockStyle.Fill;
            dgvAdjustments.EnableHeadersVisualStyles = false;
            dgvAdjustments.GridColor = Color.FromArgb(205, 225, 205);
            dgvAdjustments.Location = new Point(6, 31);
            dgvAdjustments.Margin = new Padding(0);
            dgvAdjustments.MultiSelect = false;
            dgvAdjustments.Name = "dgvAdjustments";
            dgvAdjustments.ReadOnly = true;
            dgvAdjustments.RowHeadersVisible = false;
            dgvAdjustments.RowHeadersWidth = 62;
            dgvAdjustments.RowTemplate.Height = 32;
            dgvAdjustments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdjustments.Size = new Size(1552, 435);
            dgvAdjustments.TabIndex = 0;
            dgvAdjustments.TabStop = false;
            dgvAdjustments.CellDoubleClick += dgvAdjustments_CellDoubleClick;
            dgvAdjustments.CellMouseDown += dgvAdjustments_CellMouseDown;
            dgvAdjustments.SelectionChanged += dgvAdjustments_SelectionChanged;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
            pnlHeader.Controls.Add(lblMode);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(4);
            pnlHeader.Size = new Size(1564, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Fill;
            lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(4, 4);
            lblMode.Margin = new Padding(0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1556, 48);
            lblMode.TabIndex = 0;
            lblMode.Text = "تسويات المخزون";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(flpToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 56);
            gbToolbar.Margin = new Padding(0);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(6, 4, 6, 4);
            gbToolbar.Size = new Size(1564, 83);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الشاشة";
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(btnAdd);
            flpToolbar.Controls.Add(btnView);
            flpToolbar.Controls.Add(btnPost);
            flpToolbar.Controls.Add(btnCancelDraft);
            flpToolbar.Controls.Add(btnCancelAdjustment);
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Controls.Add(btnClose);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.Location = new Point(6, 29);
            flpToolbar.Margin = new Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(6, 0, 6, 0);
            flpToolbar.Size = new Size(1552, 50);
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
            btnAdd.Location = new Point(1336, 0);
            btnAdd.Margin = new Padding(4, 0, 4, 0);
            btnAdd.MaximumSize = new Size(0, 35);
            btnAdd.MinimumSize = new Size(0, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(12, 0, 12, 0);
            btnAdd.Size = new Size(200, 35);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "➕ تسوية جديدة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.AutoSize = true;
            btnView.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnView.BackColor = Color.FromArgb(248, 249, 250);
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnView.ForeColor = Color.FromArgb(30, 41, 59);
            btnView.Location = new Point(1200, 0);
            btnView.Margin = new Padding(4, 0, 4, 0);
            btnView.MaximumSize = new Size(0, 35);
            btnView.MinimumSize = new Size(0, 35);
            btnView.Name = "btnView";
            btnView.Padding = new Padding(12, 0, 12, 0);
            btnView.Size = new Size(128, 35);
            btnView.TabIndex = 2;
            btnView.Text = "👁️ عرض";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnPost
            // 
            btnPost.AutoSize = true;
            btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPost.BackColor = Color.FromArgb(25, 135, 84);
            btnPost.FlatStyle = FlatStyle.Flat;
            btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(1060, 0);
            btnPost.Margin = new Padding(4, 0, 4, 0);
            btnPost.MaximumSize = new Size(0, 35);
            btnPost.MinimumSize = new Size(0, 35);
            btnPost.Name = "btnPost";
            btnPost.Padding = new Padding(12, 0, 12, 0);
            btnPost.Size = new Size(132, 35);
            btnPost.TabIndex = 3;
            btnPost.Text = "📤 ترحيل";
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
            // 
            // btnCancelDraft
            // 
            btnCancelDraft.AutoSize = true;
            btnCancelDraft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancelDraft.BackColor = Color.FromArgb(255, 193, 7);
            btnCancelDraft.FlatStyle = FlatStyle.Flat;
            btnCancelDraft.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancelDraft.ForeColor = Color.FromArgb(30, 41, 59);
            btnCancelDraft.Location = new Point(869, 0);
            btnCancelDraft.Margin = new Padding(4, 0, 4, 0);
            btnCancelDraft.MaximumSize = new Size(0, 35);
            btnCancelDraft.MinimumSize = new Size(0, 35);
            btnCancelDraft.Name = "btnCancelDraft";
            btnCancelDraft.Padding = new Padding(12, 0, 12, 0);
            btnCancelDraft.Size = new Size(168, 35);
            btnCancelDraft.TabIndex = 6;
            btnCancelDraft.Text = "🚫 إلغاء المسودة";
            btnCancelDraft.UseVisualStyleBackColor = false;
            btnCancelDraft.Click += btnCancelDraft_Click;
            // 
            // btnCancelAdjustment
            // 
            btnCancelAdjustment.AutoSize = true;
            btnCancelAdjustment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancelAdjustment.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelAdjustment.FlatStyle = FlatStyle.Flat;
            btnCancelAdjustment.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancelAdjustment.ForeColor = Color.White;
            btnCancelAdjustment.Location = new Point(869, 0);
            btnCancelAdjustment.Margin = new Padding(4, 0, 4, 0);
            btnCancelAdjustment.MaximumSize = new Size(0, 35);
            btnCancelAdjustment.MinimumSize = new Size(0, 35);
            btnCancelAdjustment.Name = "btnCancelAdjustment";
            btnCancelAdjustment.Padding = new Padding(12, 0, 12, 0);
            btnCancelAdjustment.Size = new Size(183, 35);
            btnCancelAdjustment.TabIndex = 4;
            btnCancelAdjustment.Text = "↩️ إلغاء الترحيل";
            btnCancelAdjustment.UseVisualStyleBackColor = false;
            btnCancelAdjustment.Click += btnCancel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(723, 0);
            btnRefresh.Margin = new Padding(4, 0, 4, 0);
            btnRefresh.MaximumSize = new Size(0, 35);
            btnRefresh.MinimumSize = new Size(0, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.Size = new Size(138, 35);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "🔄 تحديث";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(584, 0);
            btnClose.Margin = new Padding(4, 0, 4, 0);
            btnClose.MaximumSize = new Size(0, 35);
            btnClose.MinimumSize = new Size(0, 35);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(131, 35);
            btnClose.TabIndex = 0;
            btnClose.Text = "✖ إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
            pnlFilters.Controls.Add(gbFilter);
            pnlFilters.Controls.Add(btnToggleFilters);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(0, 139);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(6, 4, 6, 4);
            pnlFilters.Size = new Size(1564, 112);
            pnlFilters.TabIndex = 2;
            // 
            // gbFilter
            // 
            gbFilter.BackColor = Color.FromArgb(170, 220, 170);
            gbFilter.Controls.Add(txtFilterValue);
            gbFilter.Controls.Add(label4);
            gbFilter.Controls.Add(dtpTo);
            gbFilter.Controls.Add(label3);
            gbFilter.Controls.Add(dtpFrom);
            gbFilter.Controls.Add(label1);
            gbFilter.Controls.Add(cbStatus);
            gbFilter.Controls.Add(btnRangeMonth);
            gbFilter.Controls.Add(btnRange30);
            gbFilter.Controls.Add(btnRangeToday);
            gbFilter.Controls.Add(chkIncludeCancelled);
            gbFilter.Controls.Add(chkOnlyCancelled);
            gbFilter.Controls.Add(btnClearFilters);
            gbFilter.Dock = DockStyle.Fill;
            gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            gbFilter.Location = new Point(146, 4);
            gbFilter.Margin = new Padding(0);
            gbFilter.Name = "gbFilter";
            gbFilter.Padding = new Padding(8);
            gbFilter.RightToLeft = RightToLeft.Yes;
            gbFilter.Size = new Size(1412, 104);
            gbFilter.TabIndex = 0;
            gbFilter.TabStop = false;
            gbFilter.Text = "بحث وتصفية";
            // 
            // txtFilterValue
            // 
            txtFilterValue.BackColor = Color.White;
            txtFilterValue.Font = new Font("Tahoma", 9F);
            txtFilterValue.Location = new Point(657, 29);
            txtFilterValue.Margin = new Padding(0);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.RightToLeft = RightToLeft.Yes;
            txtFilterValue.Size = new Size(619, 29);
            txtFilterValue.TabIndex = 8;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // label4
            // 
            label4.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label4.Location = new Point(403, 32);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.Size = new Size(55, 26);
            label4.TabIndex = 4;
            label4.Text = "إلى:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpTo
            // 
            dtpTo.BackColor = Color.White;
            dtpTo.Font = new Font("Tahoma", 9F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(269, 31);
            dtpTo.Margin = new Padding(0);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 29);
            dtpTo.TabIndex = 5;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // label3
            // 
            label3.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label3.Location = new Point(596, 32);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(48, 26);
            label3.TabIndex = 2;
            label3.Text = "من:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpFrom
            // 
            dtpFrom.BackColor = Color.White;
            dtpFrom.Font = new Font("Tahoma", 9F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(462, 31);
            dtpFrom.Margin = new Padding(0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 29);
            dtpFrom.TabIndex = 3;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label1.Location = new Point(1285, 64);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(70, 26);
            label1.TabIndex = 0;
            label1.Text = "الحالة:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbStatus
            // 
            cbStatus.BackColor = Color.White;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FlatStyle = FlatStyle.Flat;
            cbStatus.Font = new Font("Tahoma", 9F);
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(1116, 63);
            cbStatus.Margin = new Padding(0);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(160, 30);
            cbStatus.TabIndex = 1;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // btnRangeMonth
            // 
            btnRangeMonth.AutoSize = true;
            btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeMonth.BackColor = Color.FromArgb(248, 249, 250);
            btnRangeMonth.FlatStyle = FlatStyle.Flat;
            btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeMonth.ForeColor = Color.FromArgb(30, 41, 59);
            btnRangeMonth.Location = new Point(227, 63);
            btnRangeMonth.Margin = new Padding(0);
            btnRangeMonth.MaximumSize = new Size(0, 35);
            btnRangeMonth.MinimumSize = new Size(0, 35);
            btnRangeMonth.Name = "btnRangeMonth";
            btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
            btnRangeMonth.Size = new Size(172, 35);
            btnRangeMonth.TabIndex = 9;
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
            btnRange30.Location = new Point(399, 63);
            btnRange30.Margin = new Padding(0);
            btnRange30.MaximumSize = new Size(0, 35);
            btnRange30.MinimumSize = new Size(0, 35);
            btnRange30.Name = "btnRange30";
            btnRange30.Padding = new Padding(12, 0, 12, 0);
            btnRange30.Size = new Size(181, 35);
            btnRange30.TabIndex = 10;
            btnRange30.Text = "📆 آخر 30 يوماً";
            btnRange30.UseVisualStyleBackColor = false;
            btnRange30.Click += btnRange30_Click;
            // 
            // btnRangeToday
            // 
            btnRangeToday.AutoSize = true;
            btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
            btnRangeToday.FlatStyle = FlatStyle.Flat;
            btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeToday.ForeColor = Color.FromArgb(30, 41, 59);
            btnRangeToday.Location = new Point(580, 63);
            btnRangeToday.Margin = new Padding(0);
            btnRangeToday.MaximumSize = new Size(0, 35);
            btnRangeToday.MinimumSize = new Size(0, 35);
            btnRangeToday.Name = "btnRangeToday";
            btnRangeToday.Padding = new Padding(12, 0, 12, 0);
            btnRangeToday.Size = new Size(121, 35);
            btnRangeToday.TabIndex = 11;
            btnRangeToday.Text = "📅 اليوم";
            btnRangeToday.UseVisualStyleBackColor = false;
            btnRangeToday.Click += btnRangeToday_Click;
            // 
            // chkIncludeCancelled
            // 
            chkIncludeCancelled.Font = new Font("Tahoma", 9F);
            chkIncludeCancelled.Location = new Point(954, 67);
            chkIncludeCancelled.Margin = new Padding(0);
            chkIncludeCancelled.Name = "chkIncludeCancelled";
            chkIncludeCancelled.Size = new Size(150, 26);
            chkIncludeCancelled.TabIndex = 12;
            chkIncludeCancelled.Text = "عرض الملغاة";
            chkIncludeCancelled.UseVisualStyleBackColor = false;
            chkIncludeCancelled.CheckedChanged += chkIncludeCancelled_CheckedChanged;
            // 
            // chkOnlyCancelled
            // 
            chkOnlyCancelled.Font = new Font("Tahoma", 9F);
            chkOnlyCancelled.Location = new Point(814, 69);
            chkOnlyCancelled.Margin = new Padding(0);
            chkOnlyCancelled.Name = "chkOnlyCancelled";
            chkOnlyCancelled.Size = new Size(140, 26);
            chkOnlyCancelled.TabIndex = 13;
            chkOnlyCancelled.Text = "الملغاة فقط";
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
            btnClearFilters.Location = new Point(8, 18);
            btnClearFilters.Margin = new Padding(0);
            btnClearFilters.MaximumSize = new Size(0, 35);
            btnClearFilters.MinimumSize = new Size(0, 35);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Padding = new Padding(12, 0, 12, 0);
            btnClearFilters.Size = new Size(204, 35);
            btnClearFilters.TabIndex = 14;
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
            btnToggleFilters.Size = new Size(140, 104);
            btnToggleFilters.TabIndex = 20;
            btnToggleFilters.Text = "🔽 إخفاء التصفية";
            btnToggleFilters.UseVisualStyleBackColor = false;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
            pnlGrid.Controls.Add(lblEmpty);
            pnlGrid.Controls.Add(dgvAdjustments);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            pnlGrid.Location = new Point(0, 251);
            pnlGrid.Margin = new Padding(0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(6);
            pnlGrid.Size = new Size(1564, 472);
            pnlGrid.TabIndex = 3;
            pnlGrid.TabStop = false;
            pnlGrid.Text = "البيانات";
            // 
            // lblEmpty
            // 
            lblEmpty.BackColor = Color.Transparent;
            lblEmpty.Dock = DockStyle.Fill;
            lblEmpty.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            lblEmpty.ForeColor = Color.FromArgb(33, 37, 41);
            lblEmpty.Location = new Point(6, 31);
            lblEmpty.Margin = new Padding(0);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Size = new Size(1552, 435);
            lblEmpty.TabIndex = 1;
            lblEmpty.Text = "لا توجد بيانات للعرض";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Visible = false;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Controls.Add(lblRecordsCount);
            pnlSummary.Dock = DockStyle.Bottom;
            pnlSummary.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            pnlSummary.Location = new Point(0, 723);
            pnlSummary.Margin = new Padding(0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(8, 18, 8, 4);
            pnlSummary.Size = new Size(1564, 60);
            pnlSummary.TabIndex = 4;
            pnlSummary.TabStop = false;
            pnlSummary.Text = "الإجماليات";
            // 
            // lblSummary
            // 
            lblSummary.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
            lblSummary.Location = new Point(9, 25);
            lblSummary.Margin = new Padding(0);
            lblSummary.Name = "lblSummary";
            lblSummary.Padding = new Padding(8, 0, 8, 0);
            lblSummary.Size = new Size(1444, 26);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "المعروض: 0 من 0 — مسودات: 0 · مُرحَّلة: 0 · ملغاة: 0";
            lblSummary.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblRecordsCount.ForeColor = Color.FromArgb(33, 37, 41);
            lblRecordsCount.Location = new Point(1455, 25);
            lblRecordsCount.Margin = new Padding(0);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(65, 22);
            lblRecordsCount.TabIndex = 1;
            lblRecordsCount.Text = "0";
            lblRecordsCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 300;
            toolTip1.BackColor = Color.White;
            toolTip1.ForeColor = Color.Black;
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
            tlpRoot.Size = new Size(1564, 783);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlSummary);
            pnlContent.Controls.Add(pnlFilters);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1564, 783);
            pnlContent.TabIndex = 0;
            // 
            // frmListInventoryAdjustments
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            CancelButton = btnClose;
            ClientSize = new Size(1564, 783);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = true;
            MinimizeBox = true;
            Name = "frmListInventoryAdjustments";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسويات المخزون";
            Load += frmListInventoryAdjustments_Load;
            contextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAdjustments).EndInit();
            pnlHeader.ResumeLayout(false);
            gbToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            pnlFilters.ResumeLayout(false);
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        #region Fields

        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem tsmiView;
        private ToolStripMenuItem tsmiPost;
        private ToolStripMenuItem tsmiCancelDraft;
        private ToolStripMenuItem tsmiCancel;
        private DataGridView dgvAdjustments;
        private Panel pnlHeader;
        private Label lblMode;
        private GroupBox gbToolbar;
        private FlowLayoutPanel flpToolbar;
        private Button btnRefresh;
        private Button btnCancelAdjustment;
        private Button btnCancelDraft;
        private Button btnPost;
        private Button btnView;
        private Button btnAdd;
        private Button btnClose;
        private Panel pnlFilters;
        private GroupBox gbFilter;
        private Button btnToggleFilters;
        private Label label4;
        private DateTimePicker dtpTo;
        private Label label3;
        private DateTimePicker dtpFrom;
        private Label label1;
        private ComboBox cbStatus;
        private Button btnRangeMonth;
        private Button btnRange30;
        private Button btnRangeToday;
        private CheckBox chkIncludeCancelled;
        private CheckBox chkOnlyCancelled;
        private Button btnClearFilters;
        private GroupBox pnlGrid;
        private Label lblEmpty;
        private GroupBox pnlSummary;
        private Label lblSummary;
        private Label lblRecordsCount;
        private ToolTip toolTip1;

        #endregion

        private TextBox txtFilterValue;

        // حاوية توسيط المحتوى
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
    }
}
