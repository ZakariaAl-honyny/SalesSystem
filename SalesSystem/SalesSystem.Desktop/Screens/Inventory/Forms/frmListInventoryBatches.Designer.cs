namespace SalesSystem.Desktop.Screens.Inventory.Forms
{
    partial class frmListInventoryBatches
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            contextMenuStrip = new ContextMenuStrip(components);
            tsmiView = new ToolStripMenuItem();
            tsmiExport = new ToolStripMenuItem();
            tsmiRefresh = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            flpToolbar = new FlowLayoutPanel();
            btnRefresh = new Button();
            btnClose = new Button();
            pnlFilters = new Panel();
            gbFilter = new GroupBox();
            label2 = new Label();
            cbFilterBy = new ComboBox();
            txtFilterValue = new TextBox();
            label1 = new Label();
            cbStatus = new ComboBox();
            label3 = new Label();
            dtpFrom = new DateTimePicker();
            label4 = new Label();
            dtpTo = new DateTimePicker();
            btnRangeToday = new Button();
            btnRange30 = new Button();
            btnRangeMonth = new Button();
            btnClearFilters = new Button();
            chkOnlyExpiringSoon = new CheckBox();
            chkOnlyExpired = new CheckBox();
            lblProduct = new Label();
            lblSelectedProduct = new Label();
            btnPickProduct = new Button();
            lblExpiryPresence = new Label();
            cbExpiryPresence = new ComboBox();
            btnToggleFilters = new Button();
            pnlGrid = new GroupBox();
            dgvBatches = new DataGridView();
            lblEmpty = new Label();
            pnlSummary = new Panel();
            lblSummary = new Label();
            toolTip1 = new ToolTip(components);
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            contextMenuStrip.SuspendLayout();
            pnlHeader.SuspendLayout();
            gbToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            pnlFilters.SuspendLayout();
            gbFilter.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBatches).BeginInit();
            pnlSummary.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Font = new Font("Tahoma", 10F);
            contextMenuStrip.ImageScalingSize = new Size(24, 24);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { tsmiView, tsmiExport, tsmiRefresh });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.RightToLeft = RightToLeft.Yes;
            contextMenuStrip.Size = new Size(244, 94);
            // 
            // tsmiView
            // 
            tsmiView.Name = "tsmiView";
            tsmiView.Size = new Size(243, 30);
            tsmiView.Text = "👁️ عرض التفاصيل";
            tsmiView.Click += tsmiView_Click;
            // 
            // tsmiExport
            // 
            tsmiExport.Name = "tsmiExport";
            tsmiExport.Size = new Size(243, 30);
            tsmiExport.Text = "📊 تصدير إلى Excel";
            tsmiExport.Click += tsmiExport_Click;
            // 
            // tsmiRefresh
            // 
            tsmiRefresh.Name = "tsmiRefresh";
            tsmiRefresh.Size = new Size(243, 30);
            tsmiRefresh.Text = "🔄 تحديث";
            tsmiRefresh.Click += tsmiRefresh_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
            pnlHeader.Controls.Add(lblMode);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1564, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Fill;
            lblMode.Font = new Font("Tahoma", 15F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Margin = new Padding(0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1564, 56);
            lblMode.TabIndex = 0;
            lblMode.Text = "دفعات المخزون — أولوية الصرف (FEFO/FIFO)";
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
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1399, 3);
            btnRefresh.MaximumSize = new Size(0, 35);
            btnRefresh.MinimumSize = new Size(0, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.Size = new Size(138, 35);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "🔄 تحديث";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = Color.FromArgb(248, 249, 250);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(14, 82, 52);
            btnClose.Location = new Point(1262, 3);
            btnClose.MaximumSize = new Size(0, 35);
            btnClose.MinimumSize = new Size(0, 35);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(131, 35);
            btnClose.TabIndex = 1;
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
            pnlFilters.Margin = new Padding(0);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(6, 4, 6, 4);
            pnlFilters.Size = new Size(1564, 112);
            pnlFilters.TabIndex = 2;
            // 
            // gbFilter
            // 
            gbFilter.BackColor = Color.FromArgb(170, 220, 170);
            gbFilter.Controls.Add(label2);
            gbFilter.Controls.Add(cbFilterBy);
            gbFilter.Controls.Add(btnClearFilters);
            gbFilter.Controls.Add(lblProduct);
            gbFilter.Controls.Add(txtFilterValue);
            gbFilter.Controls.Add(label1);
            gbFilter.Controls.Add(chkOnlyExpiringSoon);
            gbFilter.Controls.Add(chkOnlyExpired);
            gbFilter.Controls.Add(cbStatus);
            gbFilter.Controls.Add(label3);
            gbFilter.Controls.Add(dtpFrom);
            gbFilter.Controls.Add(label4);
            gbFilter.Controls.Add(dtpTo);
            gbFilter.Controls.Add(btnRangeToday);
            gbFilter.Controls.Add(btnRange30);
            gbFilter.Controls.Add(btnRangeMonth);
            gbFilter.Controls.Add(lblSelectedProduct);
            gbFilter.Controls.Add(btnPickProduct);
            gbFilter.Controls.Add(lblExpiryPresence);
            gbFilter.Controls.Add(cbExpiryPresence);
            gbFilter.Dock = DockStyle.Fill;
            gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            gbFilter.Location = new Point(146, 4);
            gbFilter.Margin = new Padding(0);
            gbFilter.Name = "gbFilter";
            gbFilter.Padding = new Padding(8);
            gbFilter.Size = new Size(1412, 104);
            gbFilter.TabIndex = 0;
            gbFilter.TabStop = false;
            gbFilter.Text = "بحث وتصفية";
            // 
            // label2
            // 
            label2.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(33, 37, 41);
            label2.Location = new Point(1316, 26);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(93, 26);
            label2.TabIndex = 0;
            label2.Text = "تصفية بـ:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbFilterBy
            // 
            cbFilterBy.BackColor = Color.White;
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FlatStyle = FlatStyle.Flat;
            cbFilterBy.Font = new Font("Tahoma", 9F);
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "الكل", "الصنف", "المستودع" });
            cbFilterBy.Location = new Point(1160, 23);
            cbFilterBy.Margin = new Padding(0);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(150, 30);
            cbFilterBy.TabIndex = 1;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.BackColor = Color.White;
            txtFilterValue.Font = new Font("Tahoma", 9F);
            txtFilterValue.Location = new Point(974, 23);
            txtFilterValue.Margin = new Padding(0);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(180, 29);
            txtFilterValue.TabIndex = 2;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // label1
            // 
            label1.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(33, 37, 41);
            label1.Location = new Point(1316, 65);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(70, 26);
            label1.TabIndex = 3;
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
            cbStatus.Items.AddRange(new object[] { "الكل", "سارية", "قاربت الانتهاء", "منتهية" });
            cbStatus.Location = new Point(1160, 62);
            cbStatus.Margin = new Padding(0);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(150, 30);
            cbStatus.TabIndex = 4;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(33, 37, 41);
            label3.Location = new Point(431, 33);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(44, 26);
            label3.TabIndex = 5;
            label3.Text = "من:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpFrom
            // 
            dtpFrom.BackColor = Color.White;
            dtpFrom.Font = new Font("Tahoma", 9F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(300, 30);
            dtpFrom.Margin = new Padding(0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(125, 29);
            dtpFrom.TabIndex = 6;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // label4
            // 
            label4.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(33, 37, 41);
            label4.Location = new Point(250, 33);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.Size = new Size(44, 26);
            label4.TabIndex = 7;
            label4.Text = "إلى:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpTo
            // 
            dtpTo.BackColor = Color.White;
            dtpTo.Font = new Font("Tahoma", 9F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(119, 30);
            dtpTo.Margin = new Padding(0);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(125, 29);
            dtpTo.TabIndex = 8;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // btnRangeToday
            // 
            btnRangeToday.AutoSize = true;
            btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeToday.BackColor = Color.FromArgb(108, 117, 125);
            btnRangeToday.FlatStyle = FlatStyle.Flat;
            btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeToday.ForeColor = Color.White;
            btnRangeToday.Location = new Point(415, 62);
            btnRangeToday.MaximumSize = new Size(0, 35);
            btnRangeToday.MinimumSize = new Size(0, 35);
            btnRangeToday.Name = "btnRangeToday";
            btnRangeToday.Padding = new Padding(12, 0, 12, 0);
            btnRangeToday.Size = new Size(121, 35);
            btnRangeToday.TabIndex = 9;
            btnRangeToday.Text = "📅 اليوم";
            btnRangeToday.UseVisualStyleBackColor = false;
            btnRangeToday.Click += btnRangeToday_Click;
            // 
            // btnRange30
            // 
            btnRange30.AutoSize = true;
            btnRange30.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRange30.BackColor = Color.FromArgb(108, 117, 125);
            btnRange30.FlatStyle = FlatStyle.Flat;
            btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRange30.ForeColor = Color.White;
            btnRange30.Location = new Point(234, 62);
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
            // btnRangeMonth
            // 
            btnRangeMonth.AutoSize = true;
            btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeMonth.BackColor = Color.FromArgb(108, 117, 125);
            btnRangeMonth.FlatStyle = FlatStyle.Flat;
            btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeMonth.ForeColor = Color.White;
            btnRangeMonth.Location = new Point(62, 62);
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
            btnClearFilters.Location = new Point(0, 20);
            btnClearFilters.Margin = new Padding(0);
            btnClearFilters.MaximumSize = new Size(0, 35);
            btnClearFilters.MinimumSize = new Size(0, 35);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Padding = new Padding(12, 0, 12, 0);
            btnClearFilters.Size = new Size(204, 35);
            btnClearFilters.TabIndex = 16;
            btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
            toolTip1.SetToolTip(btnClearFilters, "مسح كل أدوات التصفية (Esc) — لا يعيد تحميل البيانات");
            btnClearFilters.UseVisualStyleBackColor = false;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // chkOnlyExpiringSoon
            // 
            chkOnlyExpiringSoon.AutoSize = true;
            chkOnlyExpiringSoon.Font = new Font("Tahoma", 9F);
            chkOnlyExpiringSoon.ForeColor = Color.FromArgb(33, 37, 41);
            chkOnlyExpiringSoon.Location = new Point(988, 52);
            chkOnlyExpiringSoon.Margin = new Padding(0);
            chkOnlyExpiringSoon.Name = "chkOnlyExpiringSoon";
            chkOnlyExpiringSoon.Size = new Size(166, 26);
            chkOnlyExpiringSoon.TabIndex = 12;
            chkOnlyExpiringSoon.Text = "قاربت الانتهاء فقط";
            chkOnlyExpiringSoon.UseVisualStyleBackColor = false;
            chkOnlyExpiringSoon.CheckedChanged += chkOnlyExpiringSoon_CheckedChanged;
            // 
            // chkOnlyExpired
            // 
            chkOnlyExpired.AutoSize = true;
            chkOnlyExpired.Font = new Font("Tahoma", 9F);
            chkOnlyExpired.ForeColor = Color.FromArgb(33, 37, 41);
            chkOnlyExpired.Location = new Point(1025, 78);
            chkOnlyExpired.Margin = new Padding(0);
            chkOnlyExpired.Name = "chkOnlyExpired";
            chkOnlyExpired.Size = new Size(129, 26);
            chkOnlyExpired.TabIndex = 13;
            chkOnlyExpired.Text = "المنتهية فقط";
            chkOnlyExpired.UseVisualStyleBackColor = false;
            chkOnlyExpired.CheckedChanged += chkOnlyExpired_CheckedChanged;
            // 
            // lblProduct
            // 
            lblProduct.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblProduct.ForeColor = Color.FromArgb(33, 37, 41);
            lblProduct.Location = new Point(472, 27);
            lblProduct.Margin = new Padding(0);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(70, 26);
            lblProduct.TabIndex = 14;
            lblProduct.Text = "الصنف:";
            lblProduct.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSelectedProduct
            // 
            lblSelectedProduct.AutoEllipsis = true;
            lblSelectedProduct.BackColor = Color.White;
            lblSelectedProduct.BorderStyle = BorderStyle.FixedSingle;
            lblSelectedProduct.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSelectedProduct.ForeColor = Color.FromArgb(33, 37, 41);
            lblSelectedProduct.Location = new Point(542, 23);
            lblSelectedProduct.Margin = new Padding(0);
            lblSelectedProduct.Name = "lblSelectedProduct";
            lblSelectedProduct.Size = new Size(231, 30);
            lblSelectedProduct.TabIndex = 19;
            lblSelectedProduct.Text = "كل الأصناف";
            lblSelectedProduct.TextAlign = ContentAlignment.MiddleCenter;
            toolTip1.SetToolTip(lblSelectedProduct, "الصنف المختار للتصفية — «كل الأصناف» افتراضياً");
            // 
            // btnPickProduct
            // 
            btnPickProduct.AutoSize = true;
            btnPickProduct.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPickProduct.BackColor = Color.FromArgb(23, 162, 184);
            btnPickProduct.Cursor = Cursors.Hand;
            btnPickProduct.FlatAppearance.BorderSize = 0;
            btnPickProduct.FlatStyle = FlatStyle.Flat;
            btnPickProduct.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPickProduct.ForeColor = Color.White;
            btnPickProduct.Location = new Point(773, 21);
            btnPickProduct.Margin = new Padding(0);
            btnPickProduct.MaximumSize = new Size(0, 35);
            btnPickProduct.MinimumSize = new Size(0, 35);
            btnPickProduct.Name = "btnPickProduct";
            btnPickProduct.Padding = new Padding(12, 0, 12, 0);
            btnPickProduct.Size = new Size(181, 35);
            btnPickProduct.TabIndex = 15;
            btnPickProduct.Text = "✅ اختيار صنف";
            toolTip1.SetToolTip(btnPickProduct, "اختيار صنف من قائمة الأصناف بالبحث (F4)");
            btnPickProduct.UseVisualStyleBackColor = false;
            btnPickProduct.Click += btnPickProduct_Click;
            // 
            // lblExpiryPresence
            // 
            lblExpiryPresence.AutoSize = true;
            lblExpiryPresence.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblExpiryPresence.ForeColor = Color.FromArgb(33, 37, 41);
            lblExpiryPresence.Location = new Point(824, 65);
            lblExpiryPresence.Margin = new Padding(0);
            lblExpiryPresence.Name = "lblExpiryPresence";
            lblExpiryPresence.Size = new Size(117, 22);
            lblExpiryPresence.TabIndex = 18;
            lblExpiryPresence.Text = "تاريخ الانتهاء:";
            lblExpiryPresence.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbExpiryPresence
            // 
            cbExpiryPresence.BackColor = Color.White;
            cbExpiryPresence.DropDownStyle = ComboBoxStyle.DropDownList;
            cbExpiryPresence.FlatStyle = FlatStyle.Flat;
            cbExpiryPresence.Font = new Font("Tahoma", 9F);
            cbExpiryPresence.FormattingEnabled = true;
            cbExpiryPresence.Items.AddRange(new object[] { "الكل", "لها تاريخ انتهاء", "بلا تاريخ انتهاء" });
            cbExpiryPresence.Location = new Point(543, 60);
            cbExpiryPresence.Margin = new Padding(0);
            cbExpiryPresence.Name = "cbExpiryPresence";
            cbExpiryPresence.Size = new Size(281, 30);
            cbExpiryPresence.TabIndex = 17;
            cbExpiryPresence.SelectedIndexChanged += cbExpiryPresence_SelectedIndexChanged;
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
            pnlGrid.Controls.Add(dgvBatches);
            pnlGrid.Controls.Add(lblEmpty);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            pnlGrid.Location = new Point(0, 251);
            pnlGrid.Margin = new Padding(0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(6);
            pnlGrid.Size = new Size(1564, 537);
            pnlGrid.TabIndex = 3;
            pnlGrid.TabStop = false;
            pnlGrid.Text = "البيانات";
            // 
            // dgvBatches
            // 
            dgvBatches.AllowUserToAddRows = false;
            dgvBatches.AllowUserToDeleteRows = false;
            dgvBatches.AllowUserToOrderColumns = true;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 252, 245);
            dgvBatches.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvBatches.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvBatches.BorderStyle = BorderStyle.None;
            dgvBatches.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle5.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvBatches.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvBatches.ColumnHeadersHeight = 45;
            dgvBatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBatches.ContextMenuStrip = contextMenuStrip;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Tahoma", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvBatches.DefaultCellStyle = dataGridViewCellStyle6;
            dgvBatches.Dock = DockStyle.Fill;
            dgvBatches.EnableHeadersVisualStyles = false;
            dgvBatches.GridColor = Color.FromArgb(205, 225, 205);
            dgvBatches.Location = new Point(6, 31);
            dgvBatches.Margin = new Padding(0);
            dgvBatches.MultiSelect = false;
            dgvBatches.Name = "dgvBatches";
            dgvBatches.ReadOnly = true;
            dgvBatches.RowHeadersVisible = false;
            dgvBatches.RowHeadersWidth = 51;
            dgvBatches.RowTemplate.Height = 32;
            dgvBatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBatches.Size = new Size(1552, 500);
            dgvBatches.TabIndex = 0;
            dgvBatches.TabStop = false;
            dgvBatches.CellDoubleClick += dgvBatches_CellDoubleClick;
            dgvBatches.CellFormatting += dgvBatches_CellFormatting;
            dgvBatches.MouseDown += dgvBatches_MouseDown;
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
            lblEmpty.Size = new Size(1552, 500);
            lblEmpty.TabIndex = 1;
            lblEmpty.Text = "لا توجد بيانات للعرض";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Visible = false;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Dock = DockStyle.Bottom;
            pnlSummary.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            pnlSummary.Location = new Point(0, 788);
            pnlSummary.Margin = new Padding(0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(10, 18, 10, 4);
            pnlSummary.Size = new Size(1564, 52);
            pnlSummary.TabIndex = 4;
            pnlSummary.Text = "الإجماليات";
            // 
            // lblSummary
            // 
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
            lblSummary.Location = new Point(10, 18);
            lblSummary.Margin = new Padding(0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(1544, 30);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "المعروض: 0 من 0 — إجمالي الكمية: 0.000 · منتهية: 0 · قاربت الانتهاء: 0 · إجمالي القيمة: 0.00";
            lblSummary.TextAlign = ContentAlignment.MiddleCenter;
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
            tlpRoot.Size = new Size(1564, 840);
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
            pnlContent.Size = new Size(1564, 840);
            pnlContent.TabIndex = 0;
            // 
            // frmListInventoryBatches
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            CancelButton = btnClose;
            ClientSize = new Size(1564, 840);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MinimumSize = new Size(1200, 700);
            Name = "frmListInventoryBatches";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "دفعات المخزون — أولوية الصرف (FEFO/FIFO)";
            Load += frmListInventoryBatches_Load;
            contextMenuStrip.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            gbToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            pnlFilters.ResumeLayout(false);
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBatches).EndInit();
            pnlSummary.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #region Fields
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem tsmiView;
        private System.Windows.Forms.ToolStripMenuItem tsmiExport;
        private System.Windows.Forms.ToolStripMenuItem tsmiRefresh;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.Button btnToggleFilters;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnRangeToday;
        private System.Windows.Forms.Button btnRange30;
        private System.Windows.Forms.Button btnRangeMonth;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.CheckBox chkOnlyExpiringSoon;
        private System.Windows.Forms.CheckBox chkOnlyExpired;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblSelectedProduct;
        private System.Windows.Forms.Button btnPickProduct;
        private System.Windows.Forms.Label lblExpiryPresence;
        private System.Windows.Forms.ComboBox cbExpiryPresence;
        private System.Windows.Forms.GroupBox pnlGrid;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvBatches;
        private System.Windows.Forms.ToolTip toolTip1;

        // حاوية توسيط المحتوى
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
        #endregion
    }
}
