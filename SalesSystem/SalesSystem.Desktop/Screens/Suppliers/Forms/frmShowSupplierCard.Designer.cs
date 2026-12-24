namespace SalesSystem.Desktop.Suppliers.Forms;

partial class frmShowSupplierCard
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
    //   • ‏RULE-N125 + RULE-N255 (عائلة DIALOG — §2.52): المراسي Fill (ctrlSupplierCard1) يُضاف أولاً،
    //     ثم gbToolbar (Top) ثم lblMode (Top — يُرسى أولاً فيقف أعلى الشاشة) — ولا شريط أزرار سفلي.
    //   • lblTitle مُبقى للتوافق مع GreenThemeHelper.ApplyHeader(lblTitle) في .cs ويُعرض مخفياً (Visible=false).
    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnEdit = new Button();
        btnClose = new Button();
        ctrlSupplierCard1 = new SalesSystem.Desktop.Suppliers.Controls.ctrlSupplierCard();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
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
        lblTitle.Text = "(( بطاقة المورد ))";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Visible = false;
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
        lblMode.Text = "بطاقة المورد";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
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
        gbToolbar.Size = new Size(940, 76);
        gbToolbar.TabIndex = 2;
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
        flpToolbar.Size = new Size(928, 42);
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
        btnEdit.Location = new Point(792, 3);
        btnEdit.MaximumSize = new Size(0, 35);
        btnEdit.MinimumSize = new Size(0, 35);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new Padding(12, 0, 12, 0);
        btnEdit.TabIndex = 1;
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
        btnClose.Location = new Point(652, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.TabIndex = 0;
        btnClose.Text = "✖ إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // ctrlSupplierCard1
        // 
        ctrlSupplierCard1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ctrlSupplierCard1.Dock = DockStyle.Fill;
        ctrlSupplierCard1.Font = new Font("Tahoma", 10F);
        ctrlSupplierCard1.Location = new Point(0, 122);
        ctrlSupplierCard1.Name = "ctrlSupplierCard1";
        ctrlSupplierCard1.RightToLeft = RightToLeft.Yes;
        ctrlSupplierCard1.Size = new Size(940, 498);
        ctrlSupplierCard1.TabIndex = 3;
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
        tlpRoot.Size = new Size(940, 620);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(ctrlSupplierCard1);
        pnlContent.Controls.Add(lblTitle);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(940, 620);
        pnlContent.TabIndex = 0;
        // 
        // frmShowSupplierCard
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ClientSize = new Size(940, 620);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(940, 660);
        Name = "frmShowSupplierCard";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "بطاقة المورد";
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnClose;
    private SalesSystem.Desktop.Suppliers.Controls.ctrlSupplierCard ctrlSupplierCard1;
}
