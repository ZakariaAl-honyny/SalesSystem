namespace SalesSystem.Desktop.Screens.Returns.Forms
{
    partial class frmListReturns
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            pnlToolbar = new Panel();
            flpToolbar = new FlowLayoutPanel();
            btnAdd = new Button();
            btnView = new Button();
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
            chkOnlyCancelled = new CheckBox();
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
            lblSalesCaption = new Label();
            lblSalesTotal = new Label();
            lblPurchaseCaption = new Label();
            lblPurchaseTotal = new Label();
            lblSummary = new Label();
            gbFooter = new GroupBox();
            pnlFooter = new Panel();
            lblHint = new Label();
            gbGrid = new GroupBox();
            tabReturns = new TabControl();
            tpSales = new TabPage();
            lblNoSales = new Label();
            dgvSales = new DataGridView();
            colSalesId = new DataGridViewTextBoxColumn();
            colSalesReturnNo = new DataGridViewTextBoxColumn();
            colSalesDate = new DataGridViewTextBoxColumn();
            colSalesCustomer = new DataGridViewTextBoxColumn();
            colSalesTotal = new DataGridViewTextBoxColumn();
            colSalesStatus = new DataGridViewTextBoxColumn();
            ctxMenu = new ContextMenuStrip(components);
            tsmiOpen = new ToolStripMenuItem();
            tsSep1 = new ToolStripSeparator();
            tsmiRefresh = new ToolStripMenuItem();
            tpPurchases = new TabPage();
            lblNoPurchases = new Label();
            dgvPurchases = new DataGridView();
            colPurchaseId = new DataGridViewTextBoxColumn();
            colPurchaseReturnNo = new DataGridViewTextBoxColumn();
            colPurchaseDate = new DataGridViewTextBoxColumn();
            colPurchaseSupplier = new DataGridViewTextBoxColumn();
            colPurchaseTotal = new DataGridViewTextBoxColumn();
            colPurchaseStatus = new DataGridViewTextBoxColumn();
            toolTip = new ToolTip(components);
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
            tabReturns.SuspendLayout();
            tpSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ctxMenu.SuspendLayout();
            tpPurchases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).BeginInit();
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
            pnlHeader.Size = new Size(1564, 56);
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
            lblMode.Size = new Size(1564, 56);
            lblMode.TabIndex = 0;
            lblMode.Text = "إدارة المرتجعات";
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
            gbToolbar.Size = new Size(1564, 86);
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
            pnlToolbar.Size = new Size(1552, 53);
            pnlToolbar.TabIndex = 1;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(btnAdd);
            flpToolbar.Controls.Add(btnView);
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Controls.Add(btnClose);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.Location = new Point(0, 0);
            flpToolbar.Margin = new Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(10);
            flpToolbar.Size = new Size(1552, 53);
            flpToolbar.TabIndex = 0;
            flpToolbar.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = Color.FromArgb(13, 110, 253);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(1344, 10);
            btnAdd.Margin = new Padding(4, 0, 4, 0);
            btnAdd.MaximumSize = new Size(0, 35);
            btnAdd.MinimumSize = new Size(0, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(12, 0, 12, 0);
            btnAdd.Size = new Size(184, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "➕ مرتجع جديد";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.AutoSize = true;
            btnView.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnView.BackColor = Color.FromArgb(248, 249, 250);
            btnView.Cursor = Cursors.Hand;
            btnView.Enabled = false;
            btnView.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnView.ForeColor = Color.FromArgb(30, 41, 59);
            btnView.Location = new Point(1130, 10);
            btnView.Margin = new Padding(4, 0, 4, 0);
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
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(986, 10);
            btnRefresh.Margin = new Padding(4, 0, 4, 0);
            btnRefresh.MaximumSize = new Size(0, 35);
            btnRefresh.MinimumSize = new Size(0, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.Size = new Size(136, 35);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "🔄 تحديث";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(849, 10);
            btnClose.Margin = new Padding(4, 0, 4, 0);
            btnClose.MaximumSize = new Size(0, 35);
            btnClose.MinimumSize = new Size(0, 35);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(129, 35);
            btnClose.TabIndex = 3;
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
            pnlFilters.Location = new Point(0, 142);
            pnlFilters.Margin = new Padding(0);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(6, 4, 6, 4);
            pnlFilters.Size = new Size(1564, 110);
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
            gbFilter.Controls.Add(chkOnlyCancelled);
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
            gbFilter.Size = new Size(1412, 102);
            gbFilter.TabIndex = 0;
            gbFilter.TabStop = false;
            gbFilter.Text = "بحث وتصفية";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(33, 37, 41);
            label1.Location = new Point(1157, 60);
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
            cbStatus.Location = new Point(967, 58);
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
            label3.Location = new Point(699, 27);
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
            dtpFrom.Location = new Point(539, 23);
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
            label4.Location = new Point(479, 27);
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
            dtpTo.Location = new Point(319, 23);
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
            label2.Location = new Point(1157, 27);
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
            cbFilterBy.Items.AddRange(new object[] { "العميل/المورد", "رقم المرتجع", "البيان", "المبلغ" });
            cbFilterBy.Location = new Point(967, 23);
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
            txtFilterValue.Location = new Point(763, 23);
            txtFilterValue.Margin = new Padding(0);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(200, 32);
            txtFilterValue.TabIndex = 8;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // chkOnlyCancelled
            // 
            chkOnlyCancelled.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkOnlyCancelled.ForeColor = Color.FromArgb(33, 37, 41);
            chkOnlyCancelled.Location = new Point(803, 62);
            chkOnlyCancelled.Margin = new Padding(0);
            chkOnlyCancelled.Name = "chkOnlyCancelled";
            chkOnlyCancelled.Size = new Size(160, 28);
            chkOnlyCancelled.TabIndex = 9;
            chkOnlyCancelled.Text = "الملغاة فقط";
            chkOnlyCancelled.UseVisualStyleBackColor = false;
            chkOnlyCancelled.CheckedChanged += chkOnlyCancelled_CheckedChanged;
            // 
            // btnRangeToday
            // 
            btnRangeToday.AutoSize = true;
            btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
            btnRangeToday.Cursor = Cursors.Hand;
            btnRangeToday.FlatAppearance.BorderSize = 0;
            btnRangeToday.FlatStyle = FlatStyle.Flat;
            btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeToday.ForeColor = Color.FromArgb(30, 41, 59);
            btnRangeToday.Location = new Point(641, 58);
            btnRangeToday.Margin = new Padding(4, 0, 4, 0);
            btnRangeToday.MaximumSize = new Size(0, 35);
            btnRangeToday.MinimumSize = new Size(0, 35);
            btnRangeToday.Name = "btnRangeToday";
            btnRangeToday.Padding = new Padding(12, 0, 12, 0);
            btnRangeToday.Size = new Size(119, 35);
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
            btnRangeMonth.Cursor = Cursors.Hand;
            btnRangeMonth.FlatAppearance.BorderSize = 0;
            btnRangeMonth.FlatStyle = FlatStyle.Flat;
            btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRangeMonth.ForeColor = Color.FromArgb(30, 41, 59);
            btnRangeMonth.Location = new Point(276, 58);
            btnRangeMonth.Margin = new Padding(4, 0, 4, 0);
            btnRangeMonth.MaximumSize = new Size(0, 35);
            btnRangeMonth.MinimumSize = new Size(0, 35);
            btnRangeMonth.Name = "btnRangeMonth";
            btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
            btnRangeMonth.Size = new Size(170, 35);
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
            btnRange30.Cursor = Cursors.Hand;
            btnRange30.FlatAppearance.BorderSize = 0;
            btnRange30.FlatStyle = FlatStyle.Flat;
            btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRange30.ForeColor = Color.FromArgb(30, 41, 59);
            btnRange30.Location = new Point(454, 58);
            btnRange30.Margin = new Padding(4, 0, 4, 0);
            btnRange30.MaximumSize = new Size(0, 35);
            btnRange30.MinimumSize = new Size(0, 35);
            btnRange30.Name = "btnRange30";
            btnRange30.Padding = new Padding(12, 0, 12, 0);
            btnRange30.Size = new Size(179, 35);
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
            btnClearFilters.Location = new Point(10, 35);
            btnClearFilters.Margin = new Padding(0);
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
            btnToggleFilters.FlatStyle = FlatStyle.Flat;
            btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnToggleFilters.ForeColor = Color.FromArgb(30, 41, 59);
            btnToggleFilters.Location = new Point(6, 4);
            btnToggleFilters.Margin = new Padding(0);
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
            gbSummary.Size = new Size(1564, 68);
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
            pnlSummary.Size = new Size(1552, 35);
            pnlSummary.TabIndex = 3;
            // 
            // flpSummary
            // 
            flpSummary.BackColor = Color.FromArgb(170, 220, 170);
            flpSummary.Controls.Add(lblCountCaption);
            flpSummary.Controls.Add(lblRecordsCount);
            flpSummary.Controls.Add(lblSalesCaption);
            flpSummary.Controls.Add(lblSalesTotal);
            flpSummary.Controls.Add(lblPurchaseCaption);
            flpSummary.Controls.Add(lblPurchaseTotal);
            flpSummary.Controls.Add(lblSummary);
            flpSummary.Dock = DockStyle.Fill;
            flpSummary.Location = new Point(0, 0);
            flpSummary.Margin = new Padding(0);
            flpSummary.Name = "flpSummary";
            flpSummary.Padding = new Padding(10, 8, 10, 8);
            flpSummary.Size = new Size(1552, 35);
            flpSummary.TabIndex = 0;
            flpSummary.WrapContents = false;
            // 
            // lblCountCaption
            // 
            lblCountCaption.AutoSize = true;
            lblCountCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblCountCaption.Location = new Point(1372, 8);
            lblCountCaption.Margin = new Padding(4, 0, 4, 0);
            lblCountCaption.Name = "lblCountCaption";
            lblCountCaption.Size = new Size(156, 24);
            lblCountCaption.TabIndex = 0;
            lblCountCaption.Text = "عدد المرتجعات:";
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsCount.ForeColor = Color.FromArgb(33, 37, 41);
            lblRecordsCount.Location = new Point(1341, 8);
            lblRecordsCount.Margin = new Padding(4, 0, 24, 0);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(23, 24);
            lblRecordsCount.TabIndex = 1;
            lblRecordsCount.Text = "0";
            // 
            // lblSalesCaption
            // 
            lblSalesCaption.AutoSize = true;
            lblSalesCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalesCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblSalesCaption.Location = new Point(1051, 8);
            lblSalesCaption.Margin = new Padding(4, 0, 4, 0);
            lblSalesCaption.Name = "lblSalesCaption";
            lblSalesCaption.Size = new Size(262, 24);
            lblSalesCaption.TabIndex = 2;
            lblSalesCaption.Text = "إجمالي مرتجعات المبيعات:";
            // 
            // lblSalesTotal
            // 
            lblSalesTotal.AutoSize = true;
            lblSalesTotal.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalesTotal.ForeColor = Color.FromArgb(33, 37, 41);
            lblSalesTotal.Location = new Point(988, 8);
            lblSalesTotal.Margin = new Padding(4, 0, 24, 0);
            lblSalesTotal.Name = "lblSalesTotal";
            lblSalesTotal.Size = new Size(55, 24);
            lblSalesTotal.TabIndex = 3;
            lblSalesTotal.Text = "0.00";
            // 
            // lblPurchaseCaption
            // 
            lblPurchaseCaption.AutoSize = true;
            lblPurchaseCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPurchaseCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblPurchaseCaption.Location = new Point(678, 8);
            lblPurchaseCaption.Margin = new Padding(4, 0, 4, 0);
            lblPurchaseCaption.Name = "lblPurchaseCaption";
            lblPurchaseCaption.Size = new Size(282, 24);
            lblPurchaseCaption.TabIndex = 4;
            lblPurchaseCaption.Text = "إجمالي مرتجعات المشتريات:";
            // 
            // lblPurchaseTotal
            // 
            lblPurchaseTotal.AutoSize = true;
            lblPurchaseTotal.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPurchaseTotal.ForeColor = Color.FromArgb(33, 37, 41);
            lblPurchaseTotal.Location = new Point(615, 8);
            lblPurchaseTotal.Margin = new Padding(4, 0, 24, 0);
            lblPurchaseTotal.Name = "lblPurchaseTotal";
            lblPurchaseTotal.Size = new Size(55, 24);
            lblPurchaseTotal.TabIndex = 5;
            lblPurchaseTotal.Text = "0.00";
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
            lblSummary.Location = new Point(410, 8);
            lblSummary.Margin = new Padding(4, 0, 4, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(177, 24);
            lblSummary.TabIndex = 6;
            lblSummary.Text = "المعروض: 0 من 0";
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
            gbFooter.Size = new Size(1564, 80);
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
            pnlFooter.Size = new Size(1552, 47);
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
            lblHint.Size = new Size(1532, 47);
            lblHint.TabIndex = 0;
            lblHint.Text = "F2 مرتجع جديد · F3 عرض/تعديل · F5 تحديث وإرجاع التصفية · Esc مسح التصفية/إغلاق · نقر مزدوج = فتح";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbGrid
            // 
            gbGrid.BackColor = Color.FromArgb(170, 220, 170);
            gbGrid.Controls.Add(tabReturns);
            gbGrid.Dock = DockStyle.Fill;
            gbGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbGrid.ForeColor = Color.FromArgb(33, 37, 41);
            gbGrid.Location = new Point(0, 252);
            gbGrid.Name = "gbGrid";
            gbGrid.Padding = new Padding(6, 4, 6, 4);
            gbGrid.Size = new Size(1564, 461);
            gbGrid.TabIndex = 4;
            gbGrid.TabStop = false;
            gbGrid.Text = "المرتجعات";
            // 
            // tabReturns
            // 
            tabReturns.Controls.Add(tpSales);
            tabReturns.Controls.Add(tpPurchases);
            tabReturns.Dock = DockStyle.Fill;
            tabReturns.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabReturns.Location = new Point(6, 29);
            tabReturns.Margin = new Padding(0);
            tabReturns.Name = "tabReturns";
            tabReturns.RightToLeft = RightToLeft.Yes;
            tabReturns.RightToLeftLayout = true;
            tabReturns.SelectedIndex = 0;
            tabReturns.Size = new Size(1552, 428);
            tabReturns.TabIndex = 4;
            tabReturns.SelectedIndexChanged += tabReturns_SelectedIndexChanged;
            // 
            // tpSales
            // 
            tpSales.BackColor = Color.FromArgb(170, 220, 170);
            tpSales.Controls.Add(lblNoSales);
            tpSales.Controls.Add(dgvSales);
            tpSales.Location = new Point(4, 33);
            tpSales.Name = "tpSales";
            tpSales.Padding = new Padding(3);
            tpSales.Size = new Size(1544, 391);
            tpSales.TabIndex = 0;
            tpSales.Text = "مرتجعـات المبيعات";
            // 
            // lblNoSales
            // 
            lblNoSales.BackColor = Color.Transparent;
            lblNoSales.Dock = DockStyle.Fill;
            lblNoSales.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoSales.ForeColor = Color.FromArgb(33, 37, 41);
            lblNoSales.Location = new Point(3, 3);
            lblNoSales.Margin = new Padding(0);
            lblNoSales.Name = "lblNoSales";
            lblNoSales.Size = new Size(1538, 385);
            lblNoSales.TabIndex = 1;
            lblNoSales.Text = "لا توجد مرتجعات مبيعات مطابقة للمعايير الحالية";
            lblNoSales.TextAlign = ContentAlignment.MiddleCenter;
            lblNoSales.Visible = false;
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
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSales.ColumnHeadersHeight = 45;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colSalesId, colSalesReturnNo, colSalesDate, colSalesCustomer, colSalesTotal, colSalesStatus });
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
            dgvSales.Location = new Point(3, 3);
            dgvSales.Margin = new Padding(0);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.RowHeadersWidth = 51;
            dgvSales.RowTemplate.Height = 32;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(1538, 385);
            dgvSales.TabIndex = 0;
            dgvSales.TabStop = false;
            dgvSales.CellFormatting += dgvSales_CellFormatting;
            dgvSales.SelectionChanged += dgvSales_SelectionChanged;
            dgvSales.DoubleClick += dgvSales_DoubleClick;
            // 
            // colSalesId
            // 
            colSalesId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSalesId.DefaultCellStyle = dataGridViewCellStyle3;
            colSalesId.FillWeight = 5F;
            colSalesId.HeaderText = "الرقم";
            colSalesId.MinimumWidth = 55;
            colSalesId.Name = "colSalesId";
            colSalesId.ReadOnly = true;
            colSalesId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesReturnNo
            // 
            colSalesReturnNo.FillWeight = 10F;
            colSalesReturnNo.HeaderText = "رقم المرتجع";
            colSalesReturnNo.MinimumWidth = 90;
            colSalesReturnNo.Name = "colSalesReturnNo";
            colSalesReturnNo.ReadOnly = true;
            colSalesReturnNo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesDate
            // 
            colSalesDate.FillWeight = 12F;
            colSalesDate.HeaderText = "التاريخ";
            colSalesDate.MinimumWidth = 100;
            colSalesDate.Name = "colSalesDate";
            colSalesDate.ReadOnly = true;
            colSalesDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesCustomer
            // 
            colSalesCustomer.FillWeight = 40F;
            colSalesCustomer.HeaderText = "العميل";
            colSalesCustomer.MinimumWidth = 160;
            colSalesCustomer.Name = "colSalesCustomer";
            colSalesCustomer.ReadOnly = true;
            // 
            // colSalesTotal
            // 
            colSalesTotal.FillWeight = 25F;
            colSalesTotal.HeaderText = "الإجمالي";
            colSalesTotal.MinimumWidth = 120;
            colSalesTotal.Name = "colSalesTotal";
            colSalesTotal.ReadOnly = true;
            colSalesTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalesStatus
            // 
            colSalesStatus.FillWeight = 13F;
            colSalesStatus.HeaderText = "الحالة";
            colSalesStatus.MinimumWidth = 90;
            colSalesStatus.Name = "colSalesStatus";
            colSalesStatus.ReadOnly = true;
            colSalesStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ctxMenu
            // 
            ctxMenu.ImageScalingSize = new Size(24, 24);
            ctxMenu.Items.AddRange(new ToolStripItem[] { tsmiOpen, tsSep1, tsmiRefresh });
            ctxMenu.Name = "ctxMenu";
            ctxMenu.RightToLeft = RightToLeft.Yes;
            ctxMenu.Size = new Size(251, 74);
            ctxMenu.Opening += ctxMenu_Opening;
            // 
            // tsmiOpen
            // 
            tsmiOpen.Name = "tsmiOpen";
            tsmiOpen.ShortcutKeyDisplayString = "F3";
            tsmiOpen.Size = new Size(250, 32);
            tsmiOpen.Text = "👁️ فتح / تعديل";
            tsmiOpen.Click += tsmiOpen_Click;
            // 
            // tsSep1
            // 
            tsSep1.Name = "tsSep1";
            tsSep1.Size = new Size(247, 6);
            // 
            // tsmiRefresh
            // 
            tsmiRefresh.Name = "tsmiRefresh";
            tsmiRefresh.ShortcutKeyDisplayString = "F5";
            tsmiRefresh.Size = new Size(250, 32);
            tsmiRefresh.Text = "🔄 تحديث القائمة";
            tsmiRefresh.Click += tsmiRefresh_Click;
            // 
            // tpPurchases
            // 
            tpPurchases.BackColor = Color.FromArgb(170, 220, 170);
            tpPurchases.Controls.Add(lblNoPurchases);
            tpPurchases.Controls.Add(dgvPurchases);
            tpPurchases.Location = new Point(4, 33);
            tpPurchases.Name = "tpPurchases";
            tpPurchases.Padding = new Padding(3);
            tpPurchases.Size = new Size(1544, 391);
            tpPurchases.TabIndex = 1;
            tpPurchases.Text = "مرتجعـات المشتريات";
            // 
            // lblNoPurchases
            // 
            lblNoPurchases.BackColor = Color.Transparent;
            lblNoPurchases.Dock = DockStyle.Fill;
            lblNoPurchases.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoPurchases.ForeColor = Color.FromArgb(33, 37, 41);
            lblNoPurchases.Location = new Point(3, 3);
            lblNoPurchases.Margin = new Padding(0);
            lblNoPurchases.Name = "lblNoPurchases";
            lblNoPurchases.Size = new Size(1538, 385);
            lblNoPurchases.TabIndex = 1;
            lblNoPurchases.Text = "لا توجد مرتجعات مشتريات مطابقة للمعايير الحالية";
            lblNoPurchases.TextAlign = ContentAlignment.MiddleCenter;
            lblNoPurchases.Visible = false;
            // 
            // dgvPurchases
            // 
            dgvPurchases.AllowUserToAddRows = false;
            dgvPurchases.AllowUserToDeleteRows = false;
            dgvPurchases.AllowUserToOrderColumns = true;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(245, 252, 245);
            dgvPurchases.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvPurchases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchases.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvPurchases.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvPurchases.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvPurchases.ColumnHeadersHeight = 45;
            dgvPurchases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPurchases.Columns.AddRange(new DataGridViewColumn[] { colPurchaseId, colPurchaseReturnNo, colPurchaseDate, colPurchaseSupplier, colPurchaseTotal, colPurchaseStatus });
            dgvPurchases.ContextMenuStrip = ctxMenu;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvPurchases.DefaultCellStyle = dataGridViewCellStyle8;
            dgvPurchases.Dock = DockStyle.Fill;
            dgvPurchases.EnableHeadersVisualStyles = false;
            dgvPurchases.GridColor = Color.FromArgb(205, 225, 205);
            dgvPurchases.Location = new Point(3, 3);
            dgvPurchases.Margin = new Padding(0);
            dgvPurchases.MultiSelect = false;
            dgvPurchases.Name = "dgvPurchases";
            dgvPurchases.ReadOnly = true;
            dgvPurchases.RowHeadersVisible = false;
            dgvPurchases.RowHeadersWidth = 51;
            dgvPurchases.RowTemplate.Height = 32;
            dgvPurchases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchases.Size = new Size(1538, 385);
            dgvPurchases.TabIndex = 0;
            dgvPurchases.TabStop = false;
            dgvPurchases.CellFormatting += dgvPurchases_CellFormatting;
            dgvPurchases.SelectionChanged += dgvPurchases_SelectionChanged;
            dgvPurchases.DoubleClick += dgvPurchases_DoubleClick;
            // 
            // colPurchaseId
            // 
            colPurchaseId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPurchaseId.DefaultCellStyle = dataGridViewCellStyle7;
            colPurchaseId.FillWeight = 5F;
            colPurchaseId.HeaderText = "الرقم";
            colPurchaseId.MinimumWidth = 55;
            colPurchaseId.Name = "colPurchaseId";
            colPurchaseId.ReadOnly = true;
            colPurchaseId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPurchaseReturnNo
            // 
            colPurchaseReturnNo.FillWeight = 10F;
            colPurchaseReturnNo.HeaderText = "رقم المرتجع";
            colPurchaseReturnNo.MinimumWidth = 90;
            colPurchaseReturnNo.Name = "colPurchaseReturnNo";
            colPurchaseReturnNo.ReadOnly = true;
            colPurchaseReturnNo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPurchaseDate
            // 
            colPurchaseDate.FillWeight = 12F;
            colPurchaseDate.HeaderText = "التاريخ";
            colPurchaseDate.MinimumWidth = 100;
            colPurchaseDate.Name = "colPurchaseDate";
            colPurchaseDate.ReadOnly = true;
            colPurchaseDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPurchaseSupplier
            // 
            colPurchaseSupplier.FillWeight = 40F;
            colPurchaseSupplier.HeaderText = "المورد";
            colPurchaseSupplier.MinimumWidth = 160;
            colPurchaseSupplier.Name = "colPurchaseSupplier";
            colPurchaseSupplier.ReadOnly = true;
            // 
            // colPurchaseTotal
            // 
            colPurchaseTotal.FillWeight = 25F;
            colPurchaseTotal.HeaderText = "الإجمالي";
            colPurchaseTotal.MinimumWidth = 120;
            colPurchaseTotal.Name = "colPurchaseTotal";
            colPurchaseTotal.ReadOnly = true;
            colPurchaseTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPurchaseStatus
            // 
            colPurchaseStatus.FillWeight = 13F;
            colPurchaseStatus.HeaderText = "الحالة";
            colPurchaseStatus.MinimumWidth = 90;
            colPurchaseStatus.Name = "colPurchaseStatus";
            colPurchaseStatus.ReadOnly = true;
            colPurchaseStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            tlpRoot.Size = new Size(1564, 861);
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
            pnlContent.Size = new Size(1564, 861);
            pnlContent.TabIndex = 0;
            // 
            // frmListReturns
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(1564, 861);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MinimumSize = new Size(1200, 700);
            Name = "frmListReturns";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إدارة المرتجعات";
            Load += frmListReturns_Load;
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
            tabReturns.ResumeLayout(false);
            tpSales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ctxMenu.ResumeLayout(false);
            tpPurchases.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).EndInit();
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
        private System.Windows.Forms.CheckBox chkOnlyCancelled;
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
        private System.Windows.Forms.Label lblSalesCaption;
        private System.Windows.Forms.Label lblSalesTotal;
        private System.Windows.Forms.Label lblPurchaseCaption;
        private System.Windows.Forms.Label lblPurchaseTotal;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.GroupBox gbFooter;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox gbGrid;
        private System.Windows.Forms.TabControl tabReturns;
        private System.Windows.Forms.TabPage tpSales;
        private System.Windows.Forms.Label lblNoSales;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesReturnNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesStatus;
        private System.Windows.Forms.TabPage tpPurchases;
        private System.Windows.Forms.Label lblNoPurchases;
        private System.Windows.Forms.DataGridView dgvPurchases;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseReturnNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseStatus;
        private System.Windows.Forms.ContextMenuStrip ctxMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmiOpen;
        private System.Windows.Forms.ToolStripSeparator tsSep1;
        private System.Windows.Forms.ToolStripMenuItem tsmiRefresh;
        private System.Windows.Forms.ToolTip toolTip;
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
    }
}
