namespace SalesSystem.Desktop.Screens.Users.Forms;

partial class frmCRUDUserMaster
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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        lblMode = new Label();
        pnlFields = new Panel();
        lblCode = new Label();
        txtId = new TextBox();
        lblUserName = new Label();
        lblUserNameReq = new Label();
        txtUserName = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkMustChangePassword = new CheckBox();
        chkIsLocked = new CheckBox();
        chkIsActive = new CheckBox();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnReactivate = new Button();
        btnResetPassword = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        label1 = new Label();
        cbStatus = new ComboBox();
        lblSearch = new Label();
        txtSearch = new TextBox();
        chkShowInactive = new CheckBox();
        chkOnlyLocked = new CheckBox();
        chkOnlyMustChangePassword = new CheckBox();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        pnlSummary = new Panel();
        lblSummary = new Label();
        pnlGrid = new Panel();
        dgvUsers = new DataGridView();
        cmsGrid = new ContextMenuStrip(components);
        mnuEdit = new ToolStripMenuItem();
        mnuDeactivate = new ToolStripMenuItem();
        mnuRefresh = new ToolStripMenuItem();
        mnuSeparator = new ToolStripSeparator();
        mnuExport = new ToolStripMenuItem();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlFields.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
        cmsGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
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
        lblMode.Text = "(( إدارة المستخدمين ))";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFields
        // 
        pnlFields.BackColor = Color.FromArgb(170, 220, 170);
        pnlFields.Controls.Add(lblCode);
        pnlFields.Controls.Add(txtId);
        pnlFields.Controls.Add(lblUserName);
        pnlFields.Controls.Add(lblUserNameReq);
        pnlFields.Controls.Add(txtUserName);
        pnlFields.Controls.Add(lblPassword);
        pnlFields.Controls.Add(txtPassword);
        pnlFields.Controls.Add(chkMustChangePassword);
        pnlFields.Controls.Add(chkIsLocked);
        pnlFields.Controls.Add(chkIsActive);
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 50);
        pnlFields.Name = "pnlFields";
        pnlFields.Size = new Size(1432, 200);
        pnlFields.TabIndex = 1;
        // 
        // lblCode
        // 
        lblCode.AutoSize = true;
        lblCode.Location = new Point(803, 15);
        lblCode.Name = "lblCode";
        lblCode.Size = new Size(133, 24);
        lblCode.TabIndex = 0;
        lblCode.Text = "رقم المستخدم";
        // 
        // txtId
        // 
        txtId.BackColor = SystemColors.Control;
        txtId.Location = new Point(803, 42);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(110, 32);
        txtId.TabIndex = 0;
        txtId.TabStop = false;
        // 
        // lblUserName
        // 
        lblUserName.AutoSize = true;
        lblUserName.Location = new Point(574, 15);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(143, 24);
        lblUserName.TabIndex = 2;
        lblUserName.Text = "اسم المستخدم";
        // 
        // lblUserNameReq
        // 
        lblUserNameReq.AutoSize = true;
        lblUserNameReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblUserNameReq.ForeColor = Color.Red;
        lblUserNameReq.Location = new Point(548, 15);
        lblUserNameReq.Name = "lblUserNameReq";
        lblUserNameReq.Size = new Size(23, 24);
        lblUserNameReq.TabIndex = 3;
        lblUserNameReq.Text = "*";
        // 
        // txtUserName
        // 
        txtUserName.BackColor = Color.White;
        txtUserName.Location = new Point(495, 42);
        txtUserName.Name = "txtUserName";
        txtUserName.Size = new Size(300, 32);
        txtUserName.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(536, 83);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(186, 24);
        lblPassword.TabIndex = 8;
        lblPassword.Text = "كلمة المرور الافتراضية (111)";
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.White;
        txtPassword.Location = new Point(495, 110);
        txtPassword.Name = "txtPassword";
        txtPassword.ReadOnly = true;
        txtPassword.Size = new Size(257, 32);
        txtPassword.TabIndex = 4;
        txtPassword.TabStop = false;
        txtPassword.TextAlign = HorizontalAlignment.Center;
        // 
        // chkMustChangePassword
        // 
        chkMustChangePassword.AutoSize = true;
        chkMustChangePassword.Enabled = false;
        chkMustChangePassword.Location = new Point(773, 112);
        chkMustChangePassword.Name = "chkMustChangePassword";
        chkMustChangePassword.Size = new Size(292, 28);
        chkMustChangePassword.TabIndex = 7;
        chkMustChangePassword.Text = "يجب تغيير كلمة المرور (للقراءة)";
        // 
        // chkIsLocked
        // 
        chkIsLocked.AutoSize = true;
        chkIsLocked.Location = new Point(785, 160);
        chkIsLocked.Name = "chkIsLocked";
        chkIsLocked.Size = new Size(329, 28);
        chkIsLocked.TabIndex = 5;
        chkIsLocked.Text = "مقفل مؤقتاً (بسبب محاولات خاطئة)";
        // 
        // chkIsActive
        // 
        chkIsActive.AutoSize = true;
        chkIsActive.Location = new Point(496, 160);
        chkIsActive.Name = "chkIsActive";
        chkIsActive.Size = new Size(254, 28);
        chkIsActive.TabIndex = 6;
        chkIsActive.Text = "حساب نشط (غير محذوف)";
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 250);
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
        flpToolbar.Controls.Add(btnReactivate);
        flpToolbar.Controls.Add(btnResetPassword);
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
        btnSave.Location = new Point(1146, 3);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(131, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "💾 إضافة";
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
        btnEdit.Location = new Point(1010, 3);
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
        btnDelete.Location = new Point(881, 3);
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
        // btnReactivate
        // 
        btnReactivate.AutoSize = true;
        btnReactivate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnReactivate.BackColor = Color.FromArgb(23, 162, 184);
        btnReactivate.Cursor = Cursors.Hand;
        btnReactivate.Enabled = false;
        btnReactivate.FlatAppearance.BorderSize = 0;
        btnReactivate.FlatStyle = FlatStyle.Flat;
        btnReactivate.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnReactivate.ForeColor = Color.White;
        btnReactivate.Location = new Point(692, 3);
        btnReactivate.MaximumSize = new Size(0, 35);
        btnReactivate.MinimumSize = new Size(0, 35);
        btnReactivate.Name = "btnReactivate";
        btnReactivate.Padding = new Padding(12, 0, 12, 0);
        btnReactivate.Size = new Size(183, 35);
        btnReactivate.TabIndex = 4;
        btnReactivate.Text = "↺ إعادة تنشيط";
        toolTip.SetToolTip(btnReactivate, "إعادة تنشيط السجل المعطّل");
        btnReactivate.UseVisualStyleBackColor = false;
        btnReactivate.Click += btnReactivate_Click;
        // 
        // btnResetPassword
        // 
        btnResetPassword.AutoSize = true;
        btnResetPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnResetPassword.BackColor = Color.FromArgb(255, 193, 7);
        btnResetPassword.Cursor = Cursors.Hand;
        btnResetPassword.Enabled = false;
        btnResetPassword.FlatAppearance.BorderSize = 0;
        btnResetPassword.FlatStyle = FlatStyle.Flat;
        btnResetPassword.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnResetPassword.ForeColor = Color.FromArgb(33, 37, 41);
        btnResetPassword.Location = new Point(392, 3);
        btnResetPassword.MaximumSize = new Size(0, 35);
        btnResetPassword.MinimumSize = new Size(0, 35);
        btnResetPassword.Name = "btnResetPassword";
        btnResetPassword.Padding = new Padding(12, 0, 12, 0);
        btnResetPassword.Size = new Size(294, 35);
        btnResetPassword.TabIndex = 5;
        btnResetPassword.Text = "🔑 إعادة تعيين كلمة المرور";
        toolTip.SetToolTip(btnResetPassword, "إعادة تعيين كلمة المرور إلى الافتراضية (111) مع إلزام تغييرها عند الدخول — تغيير كلمة المرور متاح فقط من شاشة تغيير كلمة المرور");
        btnResetPassword.UseVisualStyleBackColor = false;
        btnResetPassword.Click += btnResetPassword_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(248, 3);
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
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(120, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(122, 35);
        btnClose.TabIndex = 6;
        btnClose.TabStop = false;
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
        pnlFilters.Location = new Point(0, 333);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1432, 112);
        pnlFilters.TabIndex = 3;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(label1);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(lblSearch);
        gbFilter.Controls.Add(txtSearch);
        gbFilter.Controls.Add(chkShowInactive);
        gbFilter.Controls.Add(chkOnlyLocked);
        gbFilter.Controls.Add(chkOnlyMustChangePassword);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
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
        // label1
        // 
        label1.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        label1.Location = new Point(1093, 62);
        label1.Margin = new Padding(0);
        label1.Name = "label1";
        label1.Size = new Size(90, 24);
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
        cbStatus.Items.AddRange(new object[] { "الكل", "نشط", "معطّل" });
        cbStatus.Location = new Point(939, 59);
        cbStatus.Margin = new Padding(0);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(146, 30);
        cbStatus.TabIndex = 1;
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
        // 
        // lblSearch
        // 
        lblSearch.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblSearch.Location = new Point(1087, 21);
        lblSearch.Margin = new Padding(0);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(76, 24);
        lblSearch.TabIndex = 2;
        lblSearch.Text = "بحث:";
        lblSearch.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.White;
        txtSearch.Font = new Font("Tahoma", 9F);
        txtSearch.Location = new Point(515, 19);
        txtSearch.Margin = new Padding(0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "ابحث باسم المستخدم أو رقمه...";
        txtSearch.Size = new Size(566, 29);
        txtSearch.TabIndex = 3;
        txtSearch.TextChanged += txtSearch_TextChanged;
        txtSearch.KeyDown += txtSearch_KeyDown;
        txtSearch.KeyPress += txtSearch_KeyPress;
        // 
        // chkShowInactive
        // 
        chkShowInactive.AutoSize = true;
        chkShowInactive.FlatStyle = FlatStyle.Flat;
        chkShowInactive.Location = new Point(741, 58);
        chkShowInactive.Margin = new Padding(0);
        chkShowInactive.Name = "chkShowInactive";
        chkShowInactive.Size = new Size(172, 26);
        chkShowInactive.TabIndex = 6;
        chkShowInactive.Text = "عرض غير النشط";
        chkShowInactive.CheckedChanged += chkShowInactive_CheckedChanged;
        // 
        // chkOnlyLocked
        // 
        chkOnlyLocked.AutoSize = true;
        chkOnlyLocked.FlatStyle = FlatStyle.Flat;
        chkOnlyLocked.Location = new Point(513, 59);
        chkOnlyLocked.Margin = new Padding(0);
        chkOnlyLocked.Name = "chkOnlyLocked";
        chkOnlyLocked.Size = new Size(222, 26);
        chkOnlyLocked.TabIndex = 7;
        chkOnlyLocked.Text = "الحسابات المقفلة فقط";
        chkOnlyLocked.CheckedChanged += chkOnlyLocked_CheckedChanged;
        // 
        // chkOnlyMustChangePassword
        // 
        chkOnlyMustChangePassword.AutoSize = true;
        chkOnlyMustChangePassword.FlatStyle = FlatStyle.Flat;
        chkOnlyMustChangePassword.Location = new Point(278, 59);
        chkOnlyMustChangePassword.Margin = new Padding(0);
        chkOnlyMustChangePassword.Name = "chkOnlyMustChangePassword";
        chkOnlyMustChangePassword.Size = new Size(224, 26);
        chkOnlyMustChangePassword.TabIndex = 8;
        chkOnlyMustChangePassword.Text = "تحتاج تغيير كلمة المرور";
        chkOnlyMustChangePassword.CheckedChanged += chkOnlyMustChangePassword_CheckedChanged;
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
        btnClearFilters.Location = new Point(28, 49);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 9;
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
        btnToggleFilters.FlatStyle = FlatStyle.Flat;
        btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnToggleFilters.ForeColor = Color.FromArgb(30, 41, 59);
        btnToggleFilters.Location = new Point(6, 4);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
        btnToggleFilters.Size = new Size(140, 104);
        btnToggleFilters.TabIndex = 25;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 791);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1432, 32);
        pnlSummary.TabIndex = 4;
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
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
        pnlGrid.Controls.Add(dgvUsers);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 445);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(10);
        pnlGrid.Size = new Size(1432, 346);
        pnlGrid.TabIndex = 5;
        // 
        // dgvUsers
        // 
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUsers.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUsers.ContextMenuStrip = cmsGrid;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvUsers.DefaultCellStyle = dataGridViewCellStyle3;
        dgvUsers.Dock = DockStyle.Fill;
        dgvUsers.EnableHeadersVisualStyles = false;
        dgvUsers.GridColor = Color.FromArgb(205, 225, 205);
        dgvUsers.Location = new Point(10, 10);
        dgvUsers.MultiSelect = false;
        dgvUsers.Name = "dgvUsers";
        dgvUsers.ReadOnly = true;
        dgvUsers.RowHeadersVisible = false;
        dgvUsers.RowHeadersWidth = 62;
        dgvUsers.RowTemplate.Height = 32;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.Size = new Size(1412, 326);
        dgvUsers.TabIndex = 0;
        dgvUsers.CellClick += dgvUsers_CellClick;
        dgvUsers.CellDoubleClick += dgvUsers_CellDoubleClick;
        // 
        // cmsGrid
        // 
        cmsGrid.BackColor = Color.White;
        cmsGrid.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmsGrid.ImageScalingSize = new Size(24, 24);
        cmsGrid.Items.AddRange(new ToolStripItem[] { mnuEdit, mnuDeactivate, mnuRefresh, mnuSeparator, mnuExport });
        cmsGrid.Name = "cmsGrid";
        cmsGrid.RightToLeft = RightToLeft.Yes;
        cmsGrid.Size = new Size(284, 130);
        cmsGrid.Opening += cmsGrid_Opening;
        // 
        // mnuEdit
        // 
        mnuEdit.Name = "mnuEdit";
        mnuEdit.Size = new Size(283, 30);
        mnuEdit.Text = "✏️ تعديل السطر المحدد";
        mnuEdit.Click += mnuEdit_Click;
        // 
        // mnuDeactivate
        // 
        mnuDeactivate.Name = "mnuDeactivate";
        mnuDeactivate.Size = new Size(283, 30);
        mnuDeactivate.Text = "🗑 تعطيل السطر المحدد";
        mnuDeactivate.Click += mnuDeactivate_Click;
        // 
        // mnuRefresh
        // 
        mnuRefresh.Name = "mnuRefresh";
        mnuRefresh.Size = new Size(283, 30);
        mnuRefresh.Text = "🔄 تحديث البيانات (F5)";
        mnuRefresh.Click += mnuRefresh_Click;
        // 
        // mnuSeparator
        // 
        mnuSeparator.Name = "mnuSeparator";
        mnuSeparator.Size = new Size(280, 6);
        // 
        // mnuExport
        // 
        mnuExport.Name = "mnuExport";
        mnuExport.Size = new Size(283, 30);
        mnuExport.Text = "📊 تصدير إلى Excel";
        mnuExport.Click += mnuExport_Click;
        // 
        // errorProvider
        // 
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
        tlpRoot.Size = new Size(1432, 823);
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
        pnlContent.Size = new Size(1432, 823);
        pnlContent.TabIndex = 0;
        // 
        // frmCRUDUserMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1432, 823);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MinimumSize = new Size(1200, 723);
        Name = "frmCRUDUserMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "إدارة المستخدمين";
        Load += frmUserMaster_Load;
        pnlFields.ResumeLayout(false);
        pnlFields.PerformLayout();
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        pnlSummary.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
        cmsGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.Label lblCode;
    private System.Windows.Forms.TextBox txtId;
    private System.Windows.Forms.Label lblUserName;
    private System.Windows.Forms.Label lblUserNameReq;
    private System.Windows.Forms.TextBox txtUserName;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.CheckBox chkMustChangePassword;
    private System.Windows.Forms.CheckBox chkIsLocked;
    private System.Windows.Forms.CheckBox chkIsActive;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnReactivate;
    private System.Windows.Forms.Button btnResetPassword;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.GroupBox gbFilter;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ComboBox cbStatus;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.CheckBox chkShowInactive;
    private System.Windows.Forms.CheckBox chkOnlyLocked;
    private System.Windows.Forms.CheckBox chkOnlyMustChangePassword;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.DataGridView dgvUsers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colIsLocked;
    private System.Windows.Forms.DataGridViewTextBoxColumn colIsActive;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.ContextMenuStrip cmsGrid;
    private System.Windows.Forms.ToolStripMenuItem mnuEdit;
    private System.Windows.Forms.ToolStripMenuItem mnuDeactivate;
    private System.Windows.Forms.ToolStripMenuItem mnuRefresh;
    private System.Windows.Forms.ToolStripSeparator mnuSeparator;
    private System.Windows.Forms.ToolStripMenuItem mnuExport;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
