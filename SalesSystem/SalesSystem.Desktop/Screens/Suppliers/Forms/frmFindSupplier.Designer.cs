namespace SalesSystem.Desktop.Suppliers.Forms;

partial class frmFindSupplier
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

    // ملاحظات المصمّم:
    //   • المصمّم = التشغيل (RULE-N134 / RULE-N140 / RULE-N204): كل لون بالقيمة الحرفية نفسها
    //     التي يطبّقها GreenThemeHelper وقت التشغيل، وبصيغة Convert.ToInt32.
    //   • ‏RULE-N255 (عائلة DIALOG): lblMode ← gbToolbar «أوامر الشاشة» أعلى ← المحتوى — بلا أزرار سفلية.
    //   • ‏RULE-N125: ترتيب الإضافة [المحتوى] ← gbToolbar ← lblMode (يُرسى الأخير أولاً: Top ثم Top ثم Fill).
    private void InitializeComponent()
    {
        lblMode = new Label();
        btnSelect = new Button();
        btnClose = new Button();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        ctrlSupplierCardWithFilter1 = new SalesSystem.Desktop.Suppliers.Controls.ctrlSupplierCardWithFilter();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // lblMode
        // 
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(940, 46);
        lblMode.TabIndex = 0;
        lblMode.Text = "البحث عن مورد";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnSelect
        // 
        btnSelect.AutoSize = true;
        btnSelect.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSelect.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnSelect.Cursor = Cursors.Hand;
        btnSelect.DialogResult = DialogResult.OK;
        btnSelect.Enabled = false;
        btnSelect.FlatAppearance.BorderSize = 0;
        btnSelect.FlatStyle = FlatStyle.Flat;
        btnSelect.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSelect.ForeColor = System.Drawing.Color.White;
        btnSelect.Location = new Point(6, 3);
        btnSelect.MaximumSize = new Size(0, 35);
        btnSelect.MinimumSize = new Size(0, 35);
        btnSelect.Name = "btnSelect";
        btnSelect.Padding = new Padding(12, 0, 12, 0);
        btnSelect.TabIndex = 0;
        btnSelect.Text = "✅ اختيار";
        btnSelect.UseVisualStyleBackColor = false;
        btnSelect.Click += btnSelect_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.Cursor = Cursors.Hand;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(142, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // ctrlSupplierCardWithFilter1
        // 
        ctrlSupplierCardWithFilter1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ctrlSupplierCardWithFilter1.Dock = DockStyle.Fill;
        ctrlSupplierCardWithFilter1.Font = new Font("Tahoma", 10F);
        ctrlSupplierCardWithFilter1.Location = new Point(0, 124);
        ctrlSupplierCardWithFilter1.Name = "ctrlSupplierCardWithFilter1";
        ctrlSupplierCardWithFilter1.RightToLeft = RightToLeft.Yes;
        ctrlSupplierCardWithFilter1.Size = new Size(940, 570);
        ctrlSupplierCardWithFilter1.TabIndex = 0;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 46);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(940, 78);
        gbToolbar.TabIndex = 2;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnSelect);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(928, 45);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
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
        tlpRoot.Padding = new Padding(0);
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(940, 694);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(ctrlSupplierCardWithFilter1);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(940, 694);
        pnlContent.TabIndex = 0;
        // 
        // frmFindSupplier
        // 
        AcceptButton = btnSelect;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        CancelButton = btnClose;
        ClientSize = new Size(940, 694);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = true;
        MinimumSize = new Size(940, 694);
        MinimizeBox = true;
        Name = "frmFindSupplier";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "البحث عن مورد";
        Shown += frmFindSupplier_Shown;
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Button btnSelect;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private SalesSystem.Desktop.Suppliers.Controls.ctrlSupplierCardWithFilter ctrlSupplierCardWithFilter1;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
