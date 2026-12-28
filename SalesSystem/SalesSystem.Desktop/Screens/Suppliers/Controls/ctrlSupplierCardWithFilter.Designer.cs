namespace SalesSystem.Desktop.Suppliers.Controls;

partial class ctrlSupplierCardWithFilter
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
    //   • ‏RULE-N145: gbFilters وأدواته وزرّاه عناصر دائمة — مُعلنة هنا ولا تُبنى وقت التشغيل.
    //   • ‏RULE-N125: ctrlSupplierCard1 هو المراسي Fill ويُضاف أولاً، وgbFilters (Top) بعده.
    //   • ‏صندوق بحث واحد باقتراحات (ComboBox) بدل «تصفية بـ + نص + زر بحث» — نفس قرار المالك
    //     المُعتمد في وحدة العملاء (F-002 جولة 4).
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        toolTip1 = new ToolTip(components);
        btnReload = new Button();
        gbFilters = new GroupBox();
        label1 = new Label();
        cbSupplier = new ComboBox();
        btnAddNew = new Button();
        ctrlSupplierCard1 = new ctrlSupplierCard();
        gbFilters.SuspendLayout();
        SuspendLayout();
        // 
        // btnReload
        // 
        btnReload.AutoSize = true;
        btnReload.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnReload.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnReload.Cursor = Cursors.Hand;
        btnReload.FlatAppearance.BorderSize = 0;
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnReload.ForeColor = System.Drawing.Color.White;
        btnReload.Location = new Point(614, 36);
        btnReload.MaximumSize = new Size(0, 35);
        btnReload.MinimumSize = new Size(0, 35);
        btnReload.Name = "btnReload";
        btnReload.Padding = new Padding(12, 0, 12, 0);
        btnReload.Size = new Size(136, 35);
        btnReload.TabIndex = 2;
        btnReload.Text = "🔄 تحديث";
        toolTip1.SetToolTip(btnReload, "إعادة تحميل قائمة الموردين");
        btnReload.UseVisualStyleBackColor = false;
        btnReload.Click += btnReload_Click;
        // 
        // gbFilters
        // 
        gbFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(235), Convert.ToInt32(245), Convert.ToInt32(235));
        gbFilters.Controls.Add(label1);
        gbFilters.Controls.Add(cbSupplier);
        gbFilters.Controls.Add(btnReload);
        gbFilters.Controls.Add(btnAddNew);
        gbFilters.Dock = DockStyle.Top;
        gbFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbFilters.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbFilters.Location = new Point(0, 0);
        gbFilters.Name = "gbFilters";
        gbFilters.Padding = new Padding(8);
        gbFilters.Size = new Size(900, 78);
        gbFilters.TabIndex = 0;
        gbFilters.TabStop = false;
        gbFilters.Text = "بحث وتصفية";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        label1.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        label1.Location = new Point(456, 41);
        label1.Name = "label1";
        label1.Size = new Size(152, 24);
        label1.TabIndex = 0;
        label1.Text = "ابحث عن مورد:";
        label1.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cbSupplier
        // 
        cbSupplier.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cbSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;
        cbSupplier.BackColor = System.Drawing.Color.White;
        cbSupplier.FlatStyle = FlatStyle.Flat;
        cbSupplier.Font = new Font("Tahoma", 10F);
        cbSupplier.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cbSupplier.FormattingEnabled = true;
        cbSupplier.Location = new Point(130, 37);
        cbSupplier.MaxDropDownItems = 20;
        cbSupplier.Name = "cbSupplier";
        cbSupplier.RightToLeft = RightToLeft.Yes;
        cbSupplier.Size = new Size(320, 32);
        cbSupplier.TabIndex = 1;
        cbSupplier.SelectedIndexChanged += cbSupplier_SelectedIndexChanged;
        cbSupplier.KeyDown += cbSupplier_KeyDown;
        // 
        // btnAddNew
        // 
        btnAddNew.AutoSize = true;
        btnAddNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnAddNew.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(13), Convert.ToInt32(110), Convert.ToInt32(253));
        btnAddNew.Cursor = Cursors.Hand;
        btnAddNew.FlatAppearance.BorderSize = 0;
        btnAddNew.FlatStyle = FlatStyle.Flat;
        btnAddNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnAddNew.ForeColor = System.Drawing.Color.White;
        btnAddNew.Location = new Point(756, 36);
        btnAddNew.MaximumSize = new Size(0, 35);
        btnAddNew.MinimumSize = new Size(0, 35);
        btnAddNew.Name = "btnAddNew";
        btnAddNew.Padding = new Padding(12, 0, 12, 0);
        btnAddNew.Size = new Size(120, 35);
        btnAddNew.TabIndex = 3;
        btnAddNew.Text = "🆕 جديد";
        btnAddNew.UseVisualStyleBackColor = false;
        btnAddNew.Click += btnAddNew_Click;
        // 
        // ctrlSupplierCard1
        // 
        ctrlSupplierCard1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ctrlSupplierCard1.Dock = DockStyle.Fill;
        ctrlSupplierCard1.Font = new Font("Tahoma", 10F);
        ctrlSupplierCard1.Location = new Point(0, 78);
        ctrlSupplierCard1.Name = "ctrlSupplierCard1";
        ctrlSupplierCard1.RightToLeft = RightToLeft.Yes;
        ctrlSupplierCard1.Size = new Size(900, 482);
        ctrlSupplierCard1.TabIndex = 1;
        // 
        // ctrlSupplierCardWithFilter
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        Controls.Add(ctrlSupplierCard1);
        Controls.Add(gbFilters);
        Font = new Font("Tahoma", 10F);
        Name = "ctrlSupplierCardWithFilter";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(900, 560);
        gbFilters.ResumeLayout(false);
        gbFilters.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.GroupBox gbFilters;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ComboBox cbSupplier;
    private System.Windows.Forms.Button btnReload;
    private System.Windows.Forms.Button btnAddNew;
    private ctrlSupplierCard ctrlSupplierCard1;
}
