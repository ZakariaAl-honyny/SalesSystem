namespace SalesSystem.Desktop.Screens.Settings.Forms;

partial class frmBackup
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
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        pnlHeader = new Panel();
        lblSubtitle = new Label();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnCreateBackup = new Button();
        btnRestoreBackup = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        flpBackupFolder = new FlowLayoutPanel();
        lblBackupFolder = new Label();
        txtBackupFolderPath = new TextBox();
        btnOpenBackupFolder = new Button();
        btnChangeBackupFolder = new Button();
        btnImportBackup = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        label2 = new Label();
        cbFilterBy = new ComboBox();
        txtFilterValue = new TextBox();
        label1 = new Label();
        dtpFrom = new DateTimePicker();
        label3 = new Label();
        dtpTo = new DateTimePicker();
        btnRangeToday = new Button();
        btnRangeMonth = new Button();
        btnRange30 = new Button();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        pnlGrid = new Panel();
        lblEmpty = new Label();
        gbBackups = new GroupBox();
        dgvBackups = new DataGridView();
        colFileName = new DataGridViewTextBoxColumn();
        colCreatedAt = new DataGridViewTextBoxColumn();
        cmsBackups = new ContextMenuStrip(components);
        createBackupToolStripMenuItem = new ToolStripMenuItem();
        restoreToolStripMenuItem = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        refreshToolStripMenuItem = new ToolStripMenuItem();
        pnlSummary = new Panel();
        gbSummary = new GroupBox();
        lblSummary = new Label();
        pnlFooter = new Panel();
        lblStatus = new Label();
        toolTip = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlHeader.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        flpBackupFolder.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        pnlGrid.SuspendLayout();
        gbBackups.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBackups).BeginInit();
        cmsBackups.SuspendLayout();
        pnlSummary.SuspendLayout();
        gbSummary.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblMode);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1100, 76);
        pnlHeader.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.BackColor = Color.FromArgb(14, 165, 103);
        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblSubtitle.ForeColor = Color.White;
        lblSubtitle.Location = new Point(0, 40);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Padding = new Padding(12, 0, 12, 0);
        lblSubtitle.Size = new Size(1100, 36);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "ينشئ نسخة كاملة من قاعدة البيانات ويستعيدها — الاستعادة تستبدل البيانات الحالية بالكامل.";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1100, 40);
        lblMode.TabIndex = 0;
        lblMode.Text = "النسخ الاحتياطي";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Controls.Add(flpBackupFolder);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 76);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1100, 125);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnCreateBackup);
        flpToolbar.Controls.Add(btnRestoreBackup);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1088, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnCreateBackup
        // 
        btnCreateBackup.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnCreateBackup.AutoSize = true;
        btnCreateBackup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCreateBackup.BackColor = Color.FromArgb(25, 135, 84);
        btnCreateBackup.Cursor = Cursors.Hand;
        btnCreateBackup.FlatAppearance.BorderSize = 0;
        btnCreateBackup.FlatStyle = FlatStyle.Flat;
        btnCreateBackup.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnCreateBackup.ForeColor = Color.White;
        btnCreateBackup.Location = new Point(764, 0);
        btnCreateBackup.Margin = new Padding(0, 0, 8, 0);
        btnCreateBackup.MaximumSize = new Size(0, 35);
        btnCreateBackup.MinimumSize = new Size(0, 35);
        btnCreateBackup.Name = "btnCreateBackup";
        btnCreateBackup.Padding = new Padding(12, 0, 12, 0);
        btnCreateBackup.Size = new Size(312, 35);
        btnCreateBackup.TabIndex = 0;
        btnCreateBackup.Text = "🗄️ إنشاء نسخة احتياطية الآن";
        toolTip.SetToolTip(btnCreateBackup, "إنشاء نسخة كاملة الآن (F2)");
        btnCreateBackup.UseVisualStyleBackColor = false;
        btnCreateBackup.Click += btnCreateBackup_Click;
        // 
        // btnRestoreBackup
        // 
        btnRestoreBackup.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnRestoreBackup.AutoSize = true;
        btnRestoreBackup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRestoreBackup.BackColor = Color.FromArgb(220, 53, 69);
        btnRestoreBackup.Cursor = Cursors.Hand;
        btnRestoreBackup.FlatAppearance.BorderSize = 0;
        btnRestoreBackup.FlatStyle = FlatStyle.Flat;
        btnRestoreBackup.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRestoreBackup.ForeColor = Color.White;
        btnRestoreBackup.Location = new Point(447, 0);
        btnRestoreBackup.Margin = new Padding(0, 0, 8, 0);
        btnRestoreBackup.MaximumSize = new Size(0, 35);
        btnRestoreBackup.MinimumSize = new Size(0, 35);
        btnRestoreBackup.Name = "btnRestoreBackup";
        btnRestoreBackup.Padding = new Padding(12, 0, 12, 0);
        btnRestoreBackup.Size = new Size(309, 35);
        btnRestoreBackup.TabIndex = 1;
        btnRestoreBackup.Text = "♻️ استعادة النسخة المحددة";
        toolTip.SetToolTip(btnRestoreBackup, "استعادة النسخة المحددة — تستبدل كل البيانات الحالية (F4)");
        btnRestoreBackup.UseVisualStyleBackColor = false;
        btnRestoreBackup.Click += btnRestoreBackup_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(254, 0);
        btnRefresh.Margin = new Padding(0, 0, 8, 0);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(185, 35);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "🔄 تحديث (F5)";
        toolTip.SetToolTip(btnRefresh, "إعادة تحميل كل بيانات الشاشة وإرجاع التصفية إلى الافتراضي (F5)");
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.Cursor = Cursors.Hand;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(60, 0);
        btnClose.Margin = new Padding(0);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(186, 35);
        btnClose.TabIndex = 3;
        btnClose.Text = "✖ إغلاق (Esc)";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // flpBackupFolder
        // 
        flpBackupFolder.BackColor = Color.FromArgb(170, 220, 170);
        flpBackupFolder.Controls.Add(lblBackupFolder);
        flpBackupFolder.Controls.Add(txtBackupFolderPath);
        flpBackupFolder.Controls.Add(btnOpenBackupFolder);
        flpBackupFolder.Controls.Add(btnChangeBackupFolder);
        flpBackupFolder.Controls.Add(btnImportBackup);
        flpBackupFolder.Dock = DockStyle.Bottom;
        flpBackupFolder.FlowDirection = FlowDirection.RightToLeft;
        flpBackupFolder.Location = new Point(6, 79);
        flpBackupFolder.Margin = new Padding(0);
        flpBackupFolder.Name = "flpBackupFolder";
        flpBackupFolder.Padding = new Padding(6, 2, 6, 2);
        flpBackupFolder.Size = new Size(1088, 42);
        flpBackupFolder.TabIndex = 1;
        flpBackupFolder.WrapContents = false;
        // 
        // lblBackupFolder
        // 
        lblBackupFolder.AutoSize = true;
        lblBackupFolder.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblBackupFolder.ForeColor = Color.FromArgb(33, 37, 41);
        lblBackupFolder.Location = new Point(996, 8);
        lblBackupFolder.Margin = new Padding(0, 6, 0, 0);
        lblBackupFolder.Name = "lblBackupFolder";
        lblBackupFolder.Size = new Size(86, 22);
        lblBackupFolder.TabIndex = 0;
        lblBackupFolder.Text = "مجلد النسخ الاحتياطي:";
        // 
        // txtBackupFolderPath
        // 
        txtBackupFolderPath.BackColor = Color.White;
        txtBackupFolderPath.BorderStyle = BorderStyle.FixedSingle;
        txtBackupFolderPath.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtBackupFolderPath.Location = new Point(466, 6);
        txtBackupFolderPath.Margin = new Padding(0, 2, 6, 0);
        txtBackupFolderPath.Name = "txtBackupFolderPath";
        txtBackupFolderPath.ReadOnly = true;
        txtBackupFolderPath.RightToLeft = RightToLeft.No;
        txtBackupFolderPath.Size = new Size(524, 29);
        txtBackupFolderPath.TabIndex = 1;
        txtBackupFolderPath.TabStop = false;
        txtBackupFolderPath.TextAlign = HorizontalAlignment.Left;
        toolTip.SetToolTip(txtBackupFolderPath, "مجلد النسخ الاحتياطي الحالي");
        // 
        // btnOpenBackupFolder
        // 
        btnOpenBackupFolder.AutoSize = true;
        btnOpenBackupFolder.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnOpenBackupFolder.BackColor = Color.FromArgb(108, 117, 125);
        btnOpenBackupFolder.Cursor = Cursors.Hand;
        btnOpenBackupFolder.FlatAppearance.BorderSize = 0;
        btnOpenBackupFolder.FlatStyle = FlatStyle.Flat;
        btnOpenBackupFolder.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnOpenBackupFolder.ForeColor = Color.White;
        btnOpenBackupFolder.Location = new Point(313, 2);
        btnOpenBackupFolder.Margin = new Padding(0, 0, 8, 0);
        btnOpenBackupFolder.MaximumSize = new Size(0, 35);
        btnOpenBackupFolder.MinimumSize = new Size(0, 35);
        btnOpenBackupFolder.Name = "btnOpenBackupFolder";
        btnOpenBackupFolder.Padding = new Padding(12, 0, 12, 0);
        btnOpenBackupFolder.Size = new Size(145, 35);
        btnOpenBackupFolder.TabIndex = 2;
        btnOpenBackupFolder.Text = "📂 فتح المجلد";
        toolTip.SetToolTip(btnOpenBackupFolder, "فتح مجلد النسخ الاحتياطي في مستكشف الملفات");
        btnOpenBackupFolder.UseVisualStyleBackColor = false;
        btnOpenBackupFolder.Click += btnOpenBackupFolder_Click;
        // 
        // btnChangeBackupFolder
        // 
        btnChangeBackupFolder.AutoSize = true;
        btnChangeBackupFolder.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnChangeBackupFolder.BackColor = Color.FromArgb(108, 117, 125);
        btnChangeBackupFolder.Cursor = Cursors.Hand;
        btnChangeBackupFolder.FlatAppearance.BorderSize = 0;
        btnChangeBackupFolder.FlatStyle = FlatStyle.Flat;
        btnChangeBackupFolder.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnChangeBackupFolder.ForeColor = Color.White;
        btnChangeBackupFolder.Location = new Point(116, 2);
        btnChangeBackupFolder.Margin = new Padding(0, 0, 8, 0);
        btnChangeBackupFolder.MaximumSize = new Size(0, 35);
        btnChangeBackupFolder.MinimumSize = new Size(0, 35);
        btnChangeBackupFolder.Name = "btnChangeBackupFolder";
        btnChangeBackupFolder.Padding = new Padding(12, 0, 12, 0);
        btnChangeBackupFolder.Size = new Size(189, 35);
        btnChangeBackupFolder.TabIndex = 3;
        btnChangeBackupFolder.Text = "✏️ تغيير المجلد…";
        toolTip.SetToolTip(btnChangeBackupFolder, "اختيار مجلد آخر للنسخ الاحتياطي (يفضّل قرصاً غير قرص النظام)");
        btnChangeBackupFolder.UseVisualStyleBackColor = false;
        btnChangeBackupFolder.Click += btnChangeBackupFolder_Click;
        // 
        // btnImportBackup
        // 
        btnImportBackup.AutoSize = true;
        btnImportBackup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnImportBackup.BackColor = Color.FromArgb(13, 110, 253);
        btnImportBackup.Cursor = Cursors.Hand;
        btnImportBackup.FlatAppearance.BorderSize = 0;
        btnImportBackup.FlatStyle = FlatStyle.Flat;
        btnImportBackup.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnImportBackup.ForeColor = Color.White;
        btnImportBackup.Location = new Point(13, 2);
        btnImportBackup.Margin = new Padding(0);
        btnImportBackup.MaximumSize = new Size(0, 35);
        btnImportBackup.MinimumSize = new Size(0, 35);
        btnImportBackup.Name = "btnImportBackup";
        btnImportBackup.Padding = new Padding(12, 0, 12, 0);
        btnImportBackup.Size = new Size(95, 35);
        btnImportBackup.TabIndex = 4;
        btnImportBackup.Text = "📥 استيراد نسخة…";
        toolTip.SetToolTip(btnImportBackup, "نسخ ملف نسخة احتياطية (.bak) من فلاشة أو قرص إلى مجلد النسخ الاحتياطي");
        btnImportBackup.UseVisualStyleBackColor = false;
        btnImportBackup.Click += btnImportBackup_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 201);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1100, 120);
        pnlFilters.TabIndex = 2;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(label2);
        gbFilter.Controls.Add(cbFilterBy);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(label1);
        gbFilter.Controls.Add(dtpFrom);
        gbFilter.Controls.Add(label3);
        gbFilter.Controls.Add(dtpTo);
        gbFilter.Controls.Add(btnRangeToday);
        gbFilter.Controls.Add(btnRangeMonth);
        gbFilter.Controls.Add(btnRange30);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFilter.ForeColor = Color.FromArgb(14, 82, 52);
        gbFilter.Location = new Point(136, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(958, 112);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.ForeColor = Color.FromArgb(33, 37, 41);
        label2.Location = new Point(838, 30);
        label2.Name = "label2";
        label2.Size = new Size(86, 22);
        label2.TabIndex = 0;
        label2.Text = "تصفية بـ:";
        // 
        // cbFilterBy
        // 
        cbFilterBy.BackColor = Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.FlatStyle = FlatStyle.Flat;
        cbFilterBy.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbFilterBy.Items.AddRange(new object[] { "اسم الملف", "تاريخ النسخة" });
        cbFilterBy.Location = new Point(680, 26);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.Size = new Size(150, 30);
        cbFilterBy.TabIndex = 1;
        toolTip.SetToolTip(cbFilterBy, "عمود التصفية: اسم الملف أو تاريخ النسخة");
        cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilterValue.Location = new Point(404, 26);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.Size = new Size(264, 32);
        txtFilterValue.TabIndex = 2;
        toolTip.SetToolTip(txtFilterValue, "تصفية فورية أثناء الكتابة — Esc يمسح التصفية");
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        txtFilterValue.KeyDown += txtFilterValue_KeyDown;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.FromArgb(33, 37, 41);
        label1.Location = new Point(347, 37);
        label1.Name = "label1";
        label1.Size = new Size(43, 22);
        label1.TabIndex = 3;
        label1.Text = "من:";
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = Color.White;
        dtpFrom.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(210, 33);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(132, 29);
        dtpFrom.TabIndex = 4;
        toolTip.SetToolTip(dtpFrom, "بداية نطاق تاريخ النسخة");
        dtpFrom.ValueChanged += dtpRange_ValueChanged;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.ForeColor = Color.FromArgb(33, 37, 41);
        label3.Location = new Point(156, 37);
        label3.Name = "label3";
        label3.Size = new Size(49, 22);
        label3.TabIndex = 5;
        label3.Text = "إلى:";
        // 
        // dtpTo
        // 
        dtpTo.BackColor = Color.White;
        dtpTo.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(21, 33);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(130, 29);
        dtpTo.TabIndex = 6;
        toolTip.SetToolTip(dtpTo, "نهاية نطاق تاريخ النسخة");
        dtpTo.ValueChanged += dtpRange_ValueChanged;
        // 
        // btnRangeToday
        // 
        btnRangeToday.AutoSize = true;
        btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeToday.BackColor = Color.FromArgb(23, 162, 184);
        btnRangeToday.Cursor = Cursors.Hand;
        btnRangeToday.FlatAppearance.BorderSize = 0;
        btnRangeToday.FlatStyle = FlatStyle.Flat;
        btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeToday.ForeColor = Color.White;
        btnRangeToday.Location = new Point(356, 66);
        btnRangeToday.MaximumSize = new Size(0, 35);
        btnRangeToday.MinimumSize = new Size(0, 35);
        btnRangeToday.Name = "btnRangeToday";
        btnRangeToday.Padding = new Padding(12, 0, 12, 0);
        btnRangeToday.Size = new Size(119, 35);
        btnRangeToday.TabIndex = 7;
        btnRangeToday.Text = "📅 اليوم";
        toolTip.SetToolTip(btnRangeToday, "نسخ اليوم فقط");
        btnRangeToday.UseVisualStyleBackColor = false;
        btnRangeToday.Click += btnRangeToday_Click;
        // 
        // btnRangeMonth
        // 
        btnRangeMonth.AutoSize = true;
        btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeMonth.BackColor = Color.FromArgb(23, 162, 184);
        btnRangeMonth.Cursor = Cursors.Hand;
        btnRangeMonth.FlatAppearance.BorderSize = 0;
        btnRangeMonth.FlatStyle = FlatStyle.Flat;
        btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeMonth.ForeColor = Color.White;
        btnRangeMonth.Location = new Point(186, 66);
        btnRangeMonth.MaximumSize = new Size(0, 35);
        btnRangeMonth.MinimumSize = new Size(0, 35);
        btnRangeMonth.Name = "btnRangeMonth";
        btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
        btnRangeMonth.Size = new Size(170, 35);
        btnRangeMonth.TabIndex = 8;
        btnRangeMonth.Text = "🗓️ هذا الشهر";
        toolTip.SetToolTip(btnRangeMonth, "نسخ الشهر الحالي حتى اليوم");
        btnRangeMonth.UseVisualStyleBackColor = false;
        btnRangeMonth.Click += btnRangeMonth_Click;
        // 
        // btnRange30
        // 
        btnRange30.AutoSize = true;
        btnRange30.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRange30.BackColor = Color.FromArgb(23, 162, 184);
        btnRange30.Cursor = Cursors.Hand;
        btnRange30.FlatAppearance.BorderSize = 0;
        btnRange30.FlatStyle = FlatStyle.Flat;
        btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRange30.ForeColor = Color.White;
        btnRange30.Location = new Point(7, 66);
        btnRange30.MaximumSize = new Size(0, 35);
        btnRange30.MinimumSize = new Size(0, 35);
        btnRange30.Name = "btnRange30";
        btnRange30.Padding = new Padding(12, 0, 12, 0);
        btnRange30.Size = new Size(179, 35);
        btnRange30.TabIndex = 9;
        btnRange30.Text = "📆 آخر 30 يوماً";
        toolTip.SetToolTip(btnRange30, "نسخ آخر 30 يوماً");
        btnRange30.UseVisualStyleBackColor = false;
        btnRange30.Click += btnRange30_Click;
        // 
        // btnClearFilters
        // 
        btnClearFilters.AutoSize = true;
        btnClearFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClearFilters.BackColor = Color.FromArgb(108, 117, 125);
        btnClearFilters.Cursor = Cursors.Hand;
        btnClearFilters.FlatAppearance.BorderSize = 0;
        btnClearFilters.FlatStyle = FlatStyle.Flat;
        btnClearFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClearFilters.ForeColor = Color.White;
        btnClearFilters.Location = new Point(573, 66);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 10;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "يمسح أدوات التصفية فقط بلا إعادة تحميل");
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
        btnToggleFilters.Size = new Size(130, 112);
        btnToggleFilters.TabIndex = 1;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        toolTip.SetToolTip(btnToggleFilters, "إخفاء/إظهار لوحة التصفية — F9");
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
        pnlGrid.Controls.Add(lblEmpty);
        pnlGrid.Controls.Add(gbBackups);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 321);
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(10);
        pnlGrid.Size = new Size(1100, 335);
        pnlGrid.TabIndex = 3;
        // 
        // lblEmpty
        // 
        lblEmpty.BackColor = Color.FromArgb(170, 220, 170);
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblEmpty.ForeColor = Color.FromArgb(14, 82, 52);
        lblEmpty.Location = new Point(10, 10);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(1080, 315);
        lblEmpty.TabIndex = 0;
        lblEmpty.Text = "لا توجد نسخ احتياطية بعد — اضغط «إنشاء نسخة احتياطية الآن» لإنشاء أول نسخة.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        // 
        // gbBackups
        // 
        gbBackups.BackColor = Color.FromArgb(170, 220, 170);
        gbBackups.Controls.Add(dgvBackups);
        gbBackups.Dock = DockStyle.Fill;
        gbBackups.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbBackups.ForeColor = Color.FromArgb(14, 82, 52);
        gbBackups.Location = new Point(10, 10);
        gbBackups.Name = "gbBackups";
        gbBackups.Padding = new Padding(10);
        gbBackups.Size = new Size(1080, 315);
        gbBackups.TabIndex = 1;
        gbBackups.TabStop = false;
        gbBackups.Text = "النسخ الاحتياطية المتاحة";
        // 
        // dgvBackups
        // 
        dgvBackups.AllowUserToAddRows = false;
        dgvBackups.AllowUserToDeleteRows = false;
        dgvBackups.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 252, 245);
        dgvBackups.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvBackups.AutoGenerateColumns = false;
        dgvBackups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBackups.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvBackups.BorderStyle = BorderStyle.None;
        dgvBackups.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.SelectionForeColor = Color.White;
        dgvBackups.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvBackups.ColumnHeadersHeight = 45;
        dgvBackups.Columns.AddRange(new DataGridViewColumn[] { colFileName, colCreatedAt });
        dgvBackups.ContextMenuStrip = cmsBackups;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(14, 82, 52);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvBackups.DefaultCellStyle = dataGridViewCellStyle6;
        dgvBackups.Dock = DockStyle.Fill;
        dgvBackups.EnableHeadersVisualStyles = false;
        dgvBackups.GridColor = Color.FromArgb(205, 225, 205);
        dgvBackups.Location = new Point(10, 35);
        dgvBackups.Margin = new Padding(0);
        dgvBackups.MultiSelect = false;
        dgvBackups.Name = "dgvBackups";
        dgvBackups.ReadOnly = true;
        dgvBackups.RightToLeft = RightToLeft.Yes;
        dgvBackups.RowHeadersVisible = false;
        dgvBackups.RowHeadersWidth = 62;
        dgvBackups.RowTemplate.Height = 32;
        dgvBackups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBackups.Size = new Size(1060, 310);
        dgvBackups.TabIndex = 0;
        dgvBackups.CellDoubleClick += dgvBackups_CellDoubleClick;
        dgvBackups.CellFormatting += dgvBackups_CellFormatting;
        dgvBackups.SelectionChanged += dgvBackups_SelectionChanged;
        // 
        // colFileName
        // 
        colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileName.DataPropertyName = "FileName";
        colFileName.FillWeight = 60F;
        colFileName.HeaderText = "اسم الملف";
        colFileName.Name = "FileName";
        colFileName.ReadOnly = true;
        colFileName.Visible = true;
        // 
        // colCreatedAt
        // 
        colCreatedAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCreatedAt.DataPropertyName = "CreatedAt";
        colCreatedAt.FillWeight = 40F;
        colCreatedAt.HeaderText = "تاريخ النسخة";
        colCreatedAt.Name = "CreatedAt";
        colCreatedAt.ReadOnly = true;
        colCreatedAt.Visible = true;
        // 
        // cmsBackups
        // 
        cmsBackups.BackColor = Color.White;
        cmsBackups.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmsBackups.ImageScalingSize = new Size(24, 24);
        cmsBackups.Items.AddRange(new ToolStripItem[] { createBackupToolStripMenuItem, restoreToolStripMenuItem, toolStripSeparator1, refreshToolStripMenuItem });
        cmsBackups.Name = "cmsBackups";
        cmsBackups.RightToLeft = RightToLeft.Yes;
        cmsBackups.Size = new Size(317, 100);
        cmsBackups.Opening += cmsBackups_Opening;
        // 
        // createBackupToolStripMenuItem
        // 
        createBackupToolStripMenuItem.Name = "createBackupToolStripMenuItem";
        createBackupToolStripMenuItem.Size = new Size(316, 30);
        createBackupToolStripMenuItem.Text = "🗄️ إنشاء نسخة احتياطية";
        createBackupToolStripMenuItem.Click += createBackupToolStripMenuItem_Click;
        // 
        // restoreToolStripMenuItem
        // 
        restoreToolStripMenuItem.Name = "restoreToolStripMenuItem";
        restoreToolStripMenuItem.Size = new Size(316, 30);
        restoreToolStripMenuItem.Text = "♻️ استعادة النسخة المحددة";
        restoreToolStripMenuItem.Click += restoreToolStripMenuItem_Click;
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(313, 6);
        // 
        // refreshToolStripMenuItem
        // 
        refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
        refreshToolStripMenuItem.Size = new Size(316, 30);
        refreshToolStripMenuItem.Text = "🔄 تحديث";
        refreshToolStripMenuItem.Click += refreshToolStripMenuItem_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(gbSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 654);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Padding = new Padding(6, 4, 6, 4);
        pnlSummary.Size = new Size(1100, 62);
        pnlSummary.TabIndex = 4;
        // 
        // gbSummary
        // 
        gbSummary.BackColor = Color.FromArgb(170, 220, 170);
        gbSummary.Controls.Add(lblSummary);
        gbSummary.Dock = DockStyle.Fill;
        gbSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbSummary.ForeColor = Color.FromArgb(14, 82, 52);
        gbSummary.Location = new Point(6, 4);
        gbSummary.Name = "gbSummary";
        gbSummary.Padding = new Padding(8, 0, 8, 0);
        gbSummary.Size = new Size(1088, 54);
        gbSummary.TabIndex = 0;
        gbSummary.TabStop = false;
        gbSummary.Text = "الإجماليات";
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(8, 25);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1072, 29);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "عدد النسخ: 0 · آخر نسخة: —";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(170, 220, 170);
        pnlFooter.Controls.Add(lblStatus);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 716);
        pnlFooter.Margin = new Padding(0);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(8);
        pnlFooter.Size = new Size(1100, 60);
        pnlFooter.TabIndex = 5;
        // 
        // lblStatus
        // 
        lblStatus.BackColor = Color.FromArgb(170, 220, 170);
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStatus.ForeColor = Color.FromArgb(14, 82, 52);
        lblStatus.Location = new Point(8, 8);
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(6, 0, 6, 0);
        lblStatus.Size = new Size(1084, 44);
        lblStatus.TabIndex = 0;
        lblStatus.TextAlign = ContentAlignment.MiddleRight;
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
        tlpRoot.Size = new Size(1100, 776);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFooter);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlHeader);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1100, 776);
        pnlContent.TabIndex = 0;
        // 
        // frmBackup
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(1100, 776);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MinimumSize = new Size(980, 620);
        Name = "frmBackup";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "النسخ الاحتياطي";
        Load += frmBackup_Load;
        pnlHeader.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        flpBackupFolder.ResumeLayout(false);
        flpBackupFolder.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        pnlGrid.ResumeLayout(false);
        gbBackups.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBackups).EndInit();
        cmsBackups.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        gbSummary.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Label lblSubtitle;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnCreateBackup;
    private System.Windows.Forms.Button btnRestoreBackup;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.FlowLayoutPanel flpBackupFolder;
    private System.Windows.Forms.Label lblBackupFolder;
    private System.Windows.Forms.TextBox txtBackupFolderPath;
    private System.Windows.Forms.Button btnOpenBackupFolder;
    private System.Windows.Forms.Button btnChangeBackupFolder;
    private System.Windows.Forms.Button btnImportBackup;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.GroupBox gbFilter;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.ComboBox cbFilterBy;
    private System.Windows.Forms.TextBox txtFilterValue;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.DateTimePicker dtpFrom;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.Button btnRangeToday;
    private System.Windows.Forms.Button btnRangeMonth;
    private System.Windows.Forms.Button btnRange30;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.Label lblEmpty;
    private System.Windows.Forms.GroupBox gbBackups;
    private System.Windows.Forms.DataGridView dgvBackups;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFileName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedAt;
    private System.Windows.Forms.ContextMenuStrip cmsBackups;
    private System.Windows.Forms.ToolStripMenuItem createBackupToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem restoreToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.GroupBox gbSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
}
