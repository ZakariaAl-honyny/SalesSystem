namespace SalesSystem.Desktop.Screens.Customers.Forms;

partial class frmShowCustomerCard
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
    //   • ‏RULE-N125 + RULE-N255 (قالب DIALOG — §4.5): الترتيب من أعلى لأسفل:
    //     lblMode («بطاقة العميل») ← gbToolbar «أوامر الشاشة» (flpToolbar: btnEdit ثم btnClose) ←
    //     المحتوى ctrlCustomerCard1 (Dock = Fill). أُضيفت العناصر بترتيب: المحتوى Fill أولاً،
    //     ثم الشرائط العلوية، وlblMode آخراً — فتُرسى الشرائط أولاً ثم يتقلّص الممتد تحتها.
    //   • lblTitle يُبقى معرَّفاً (الكود الخلفي يستدعي GreenThemeHelper.ApplyHeader(lblTitle))
    //     ومخفياً (Visible = false) لأن شريط العنوان القياسي صار lblMode — فلا شريط مكرّر.
    private void InitializeComponent()
    {
        lblMode = new Label();
        lblTitle = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnEdit = new Button();
        btnClose = new Button();
        ctrlCustomerCard1 = new SalesSystem.Desktop.Screens.Customers.Controls.ctrlCustomerCard();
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
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(940, 46);
        lblMode.TabIndex = 0;
        lblMode.Text = "بطاقة العميل";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(940, 50);
        lblTitle.TabIndex = 4;
        lblTitle.Text = "(( بطاقة العميل ))";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Visible = false;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 46);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(940, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnEdit);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(928, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnEdit
        // 
        btnEdit.AutoSize = true;
        btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnEdit.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(193), Convert.ToInt32(7));
        btnEdit.Cursor = Cursors.Hand;
        btnEdit.Enabled = false;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnEdit.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(30), Convert.ToInt32(41), Convert.ToInt32(59));
        btnEdit.Margin = new Padding(6, 4, 6, 4);
        btnEdit.MaximumSize = new Size(0, 35);
        btnEdit.MinimumSize = new Size(0, 35);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new Padding(12, 0, 12, 0);
        btnEdit.TabIndex = 0;
        btnEdit.Text = "✏️ تعديل";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Margin = new Padding(6, 4, 6, 4);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // ctrlCustomerCard1
        // 
        ctrlCustomerCard1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ctrlCustomerCard1.Dock = DockStyle.Fill;
        ctrlCustomerCard1.Font = new Font("Tahoma", 10F);
        ctrlCustomerCard1.Location = new Point(0, 129);
        ctrlCustomerCard1.Name = "ctrlCustomerCard1";
        ctrlCustomerCard1.RightToLeft = RightToLeft.Yes;
        ctrlCustomerCard1.Size = new Size(940, 511);
        ctrlCustomerCard1.TabIndex = 3;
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
        tlpRoot.Size = new Size(940, 640);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(ctrlCustomerCard1);
        pnlContent.Controls.Add(lblTitle);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(940, 640);
        pnlContent.TabIndex = 0;
        // 
        // frmShowCustomerCard
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ClientSize = new Size(940, 640);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(940, 680);
        Name = "frmShowCustomerCard";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "بطاقة العميل";
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnClose;
    private SalesSystem.Desktop.Screens.Customers.Controls.ctrlCustomerCard ctrlCustomerCard1;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
