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
    //   • ‏RULE-N125: ctrlSupplierCard1 هو المراسي Fill ويُضاف أولاً، ثم pnlFooter (Bottom)
    //     ثم lblTitle (Top) — فيُرسى الشريط أولاً ويتقلّص الممتد فوقه.
    private void InitializeComponent()
    {
        lblTitle = new Label();
        pnlFooter = new Panel();
        btnEdit = new Button();
        btnClose = new Button();
        ctrlSupplierCard1 = new SalesSystem.Desktop.Suppliers.Controls.ctrlSupplierCard();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlFooter.SuspendLayout();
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
        lblTitle.TabIndex = 0;
        lblTitle.Text = "(( بطاقة المورد ))";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFooter.Controls.Add(btnEdit);
        pnlFooter.Controls.Add(btnClose);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 560);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(940, 60);
        pnlFooter.TabIndex = 1;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(193), Convert.ToInt32(7));
        btnEdit.Cursor = Cursors.Hand;
        btnEdit.Enabled = false;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnEdit.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(30), Convert.ToInt32(41), Convert.ToInt32(59));
        btnEdit.Location = new Point(662, 12);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(130, 36);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "تعديل";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnClose
        // 
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(798, 12);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(130, 36);
        btnClose.TabIndex = 0;
        btnClose.Text = "إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // ctrlSupplierCard1
        // 
        ctrlSupplierCard1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ctrlSupplierCard1.Dock = DockStyle.Fill;
        ctrlSupplierCard1.Font = new Font("Tahoma", 10F);
        ctrlSupplierCard1.Location = new Point(0, 50);
        ctrlSupplierCard1.Name = "ctrlSupplierCard1";
        ctrlSupplierCard1.RightToLeft = RightToLeft.Yes;
        ctrlSupplierCard1.Size = new Size(940, 510);
        ctrlSupplierCard1.TabIndex = 2;
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 940F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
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
        pnlContent.Controls.Add(pnlFooter);
        pnlContent.Controls.Add(lblTitle);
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
        pnlFooter.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnClose;
    private SalesSystem.Desktop.Suppliers.Controls.ctrlSupplierCard ctrlSupplierCard1;
}
