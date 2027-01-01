#nullable enable
namespace AccountingLab.Desktop.Screens;

partial class frmAccounts
{
    private System.ComponentModel.IContainer? components = null;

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
        this.lblMode = new System.Windows.Forms.Label();
        this.splitMain = new System.Windows.Forms.SplitContainer();
        this.gbTree = new System.Windows.Forms.GroupBox();
        this.tvAccounts = new System.Windows.Forms.TreeView();
        this.pnlActions = new System.Windows.Forms.FlowLayoutPanel();
        this.chkShowInactive = new System.Windows.Forms.CheckBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.btnNew = new System.Windows.Forms.Button();
        this.btnDeactivate = new System.Windows.Forms.Button();
        this.btnActivate = new System.Windows.Forms.Button();
        this.gbEditor = new System.Windows.Forms.GroupBox();
        this.tlpEditor = new System.Windows.Forms.TableLayoutPanel();
        this.lblCode = new System.Windows.Forms.Label();
        this.txtCode = new System.Windows.Forms.TextBox();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblNature = new System.Windows.Forms.Label();
        this.cmbNature = new System.Windows.Forms.ComboBox();
        this.lblParent = new System.Windows.Forms.Label();
        this.cmbParent = new System.Windows.Forms.ComboBox();
        this.chkIsLeaf = new System.Windows.Forms.CheckBox();
        this.lblDescription = new System.Windows.Forms.Label();
        this.txtDescription = new System.Windows.Forms.TextBox();
        this.lblSelectedInfo = new System.Windows.Forms.Label();
        this.btnSave = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
        this.splitMain.Panel1.SuspendLayout();
        this.splitMain.Panel2.SuspendLayout();
        this.splitMain.SuspendLayout();
        this.gbTree.SuspendLayout();
        this.pnlActions.SuspendLayout();
        this.gbEditor.SuspendLayout();
        this.tlpEditor.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblMode
        // 
        this.lblMode.BackColor = System.Drawing.Color.FromArgb(14, 110, 90);
        this.lblMode.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblMode.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
        this.lblMode.ForeColor = System.Drawing.Color.White;
        this.lblMode.Location = new System.Drawing.Point(0, 0);
        this.lblMode.Name = "lblMode";
        this.lblMode.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
        this.lblMode.Size = new System.Drawing.Size(1150, 36);
        this.lblMode.TabIndex = 0;
        this.lblMode.Text = "شجرة الحسابات";
        this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // splitMain
        // 
        this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitMain.Location = new System.Drawing.Point(0, 36);
        this.splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        this.splitMain.Panel1.Controls.Add(this.gbTree);
        this.splitMain.Panel1MinSize = 540;
        // 
        // splitMain.Panel2
        // 
        this.splitMain.Panel2.Controls.Add(this.gbEditor);
        this.splitMain.Panel2MinSize = 400;
        this.splitMain.Size = new System.Drawing.Size(1150, 664);
        this.splitMain.SplitterDistance = 560;
        this.splitMain.SplitterWidth = 6;
        this.splitMain.TabIndex = 1;
        // 
        // gbTree
        // 
        this.gbTree.Controls.Add(this.tvAccounts);
        this.gbTree.Controls.Add(this.pnlActions);
        this.gbTree.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gbTree.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
        this.gbTree.ForeColor = System.Drawing.Color.FromArgb(14, 110, 90);
        this.gbTree.Location = new System.Drawing.Point(0, 0);
        this.gbTree.Name = "gbTree";
        this.gbTree.Padding = new System.Windows.Forms.Padding(8);
        this.gbTree.Size = new System.Drawing.Size(584, 664);
        this.gbTree.TabIndex = 0;
        this.gbTree.TabStop = false;
        this.gbTree.Text = "شجرة الحسابات";
        // 
        // tvAccounts
        // 
        this.tvAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tvAccounts.Font = new System.Drawing.Font("Tahoma", 10F);
        this.tvAccounts.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.tvAccounts.HideSelection = false;
        this.tvAccounts.Location = new System.Drawing.Point(8, 72);
        this.tvAccounts.Name = "tvAccounts";
        this.tvAccounts.ShowNodeToolTips = true;
        this.tvAccounts.Size = new System.Drawing.Size(568, 584);
        this.tvAccounts.TabIndex = 1;
        this.tvAccounts.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvAccounts_AfterSelect);
        // 
        // pnlActions
        // 
        this.pnlActions.Controls.Add(this.chkShowInactive);
        this.pnlActions.Controls.Add(this.btnRefresh);
        this.pnlActions.Controls.Add(this.btnNew);
        this.pnlActions.Controls.Add(this.btnDeactivate);
        this.pnlActions.Controls.Add(this.btnActivate);
        this.pnlActions.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlActions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this.pnlActions.Location = new System.Drawing.Point(8, 24);
        this.pnlActions.Name = "pnlActions";
        this.pnlActions.Padding = new System.Windows.Forms.Padding(4);
        this.pnlActions.Size = new System.Drawing.Size(568, 48);
        this.pnlActions.TabIndex = 0;
        this.pnlActions.WrapContents = false;
        // 
        // chkShowInactive
        // 
        this.chkShowInactive.AutoSize = true;
        this.chkShowInactive.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.chkShowInactive.Location = new System.Drawing.Point(7, 12);
        this.chkShowInactive.Margin = new System.Windows.Forms.Padding(3, 8, 10, 3);
        this.chkShowInactive.Name = "chkShowInactive";
        this.chkShowInactive.Size = new System.Drawing.Size(185, 24);
        this.chkShowInactive.TabIndex = 0;
        this.chkShowInactive.Text = "إظهار الحسابات المعطّلة";
        this.chkShowInactive.UseVisualStyleBackColor = true;
        this.chkShowInactive.CheckedChanged += new System.EventHandler(this.chkShowInactive_CheckedChanged);
        // 
        // btnRefresh
        // 
        this.btnRefresh.Location = new System.Drawing.Point(198, 8);
        this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(78, 36);
        this.btnRefresh.TabIndex = 1;
        this.btnRefresh.Text = "تحديث";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        // 
        // btnNew
        // 
        this.btnNew.Location = new System.Drawing.Point(282, 8);
        this.btnNew.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
        this.btnNew.Name = "btnNew";
        this.btnNew.Size = new System.Drawing.Size(78, 36);
        this.btnNew.TabIndex = 2;
        this.btnNew.Text = "جديد";
        this.btnNew.UseVisualStyleBackColor = true;
        this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
        // 
        // btnDeactivate
        // 
        this.btnDeactivate.Location = new System.Drawing.Point(366, 8);
        this.btnDeactivate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
        this.btnDeactivate.Name = "btnDeactivate";
        this.btnDeactivate.Size = new System.Drawing.Size(78, 36);
        this.btnDeactivate.TabIndex = 3;
        this.btnDeactivate.Text = "تعطيل";
        this.btnDeactivate.UseVisualStyleBackColor = true;
        this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
        // 
        // btnActivate
        // 
        this.btnActivate.Location = new System.Drawing.Point(450, 8);
        this.btnActivate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
        this.btnActivate.Name = "btnActivate";
        this.btnActivate.Size = new System.Drawing.Size(78, 36);
        this.btnActivate.TabIndex = 4;
        this.btnActivate.Text = "تنشيط";
        this.btnActivate.UseVisualStyleBackColor = true;
        this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
        // 
        // gbEditor
        // 
        this.gbEditor.Controls.Add(this.tlpEditor);
        this.gbEditor.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gbEditor.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
        this.gbEditor.ForeColor = System.Drawing.Color.FromArgb(14, 110, 90);
        this.gbEditor.Location = new System.Drawing.Point(0, 0);
        this.gbEditor.Name = "gbEditor";
        this.gbEditor.Padding = new System.Windows.Forms.Padding(8);
        this.gbEditor.Size = new System.Drawing.Size(560, 664);
        this.gbEditor.TabIndex = 0;
        this.gbEditor.TabStop = false;
        this.gbEditor.Text = "بيانات الحساب";
        // 
        // tlpEditor
        // 
        this.tlpEditor.ColumnCount = 2;
        this.tlpEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
        this.tlpEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpEditor.Controls.Add(this.lblCode, 0, 0);
        this.tlpEditor.Controls.Add(this.txtCode, 1, 0);
        this.tlpEditor.Controls.Add(this.lblName, 0, 1);
        this.tlpEditor.Controls.Add(this.txtName, 1, 1);
        this.tlpEditor.Controls.Add(this.lblNature, 0, 2);
        this.tlpEditor.Controls.Add(this.cmbNature, 1, 2);
        this.tlpEditor.Controls.Add(this.lblParent, 0, 3);
        this.tlpEditor.Controls.Add(this.cmbParent, 1, 3);
        this.tlpEditor.Controls.Add(this.chkIsLeaf, 1, 4);
        this.tlpEditor.Controls.Add(this.lblDescription, 0, 5);
        this.tlpEditor.Controls.Add(this.txtDescription, 1, 5);
        this.tlpEditor.Controls.Add(this.lblSelectedInfo, 0, 6);
        this.tlpEditor.Controls.Add(this.btnSave, 1, 7);
        this.tlpEditor.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpEditor.Location = new System.Drawing.Point(8, 24);
        this.tlpEditor.Name = "tlpEditor";
        this.tlpEditor.Padding = new System.Windows.Forms.Padding(6);
        this.tlpEditor.RowCount = 8;
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
        this.tlpEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
        this.tlpEditor.Size = new System.Drawing.Size(544, 632);
        this.tlpEditor.TabIndex = 0;
        this.tlpEditor.SetColumnSpan(this.lblSelectedInfo, 2);
        // 
        // lblCode
        // 
        this.lblCode.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblCode.Font = new System.Drawing.Font("Tahoma", 10F);
        this.lblCode.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.lblCode.Location = new System.Drawing.Point(349, 6);
        this.lblCode.Name = "lblCode";
        this.lblCode.Size = new System.Drawing.Size(114, 44);
        this.lblCode.TabIndex = 0;
        this.lblCode.Text = "كود الحساب:";
        this.lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // txtCode
        // 
        this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCode.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtCode.Font = new System.Drawing.Font("Tahoma", 10F);
        this.txtCode.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.txtCode.Location = new System.Drawing.Point(6, 14);
        this.txtCode.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
        this.txtCode.Name = "txtCode";
        this.txtCode.Size = new System.Drawing.Size(337, 24);
        this.txtCode.TabIndex = 1;
        // 
        // lblName
        // 
        this.lblName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblName.Font = new System.Drawing.Font("Tahoma", 10F);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.lblName.Location = new System.Drawing.Point(349, 50);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(114, 44);
        this.lblName.TabIndex = 2;
        this.lblName.Text = "اسم الحساب:";
        this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // txtName
        // 
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtName.Font = new System.Drawing.Font("Tahoma", 10F);
        this.txtName.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.txtName.Location = new System.Drawing.Point(6, 58);
        this.txtName.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(337, 24);
        this.txtName.TabIndex = 3;
        // 
        // lblNature
        // 
        this.lblNature.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblNature.Font = new System.Drawing.Font("Tahoma", 10F);
        this.lblNature.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.lblNature.Location = new System.Drawing.Point(349, 94);
        this.lblNature.Name = "lblNature";
        this.lblNature.Size = new System.Drawing.Size(114, 44);
        this.lblNature.TabIndex = 4;
        this.lblNature.Text = "الطبيعة:";
        this.lblNature.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // cmbNature
        // 
        this.cmbNature.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbNature.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbNature.Font = new System.Drawing.Font("Tahoma", 10F);
        this.cmbNature.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.cmbNature.FormattingEnabled = true;
        this.cmbNature.Items.AddRange(new object[] {
            "أصول",
            "التزامات",
            "حقوق ملكية",
            "إيرادات",
            "مصروفات"});
        this.cmbNature.Location = new System.Drawing.Point(6, 103);
        this.cmbNature.Margin = new System.Windows.Forms.Padding(0, 9, 0, 9);
        this.cmbNature.Name = "cmbNature";
        this.cmbNature.Size = new System.Drawing.Size(337, 24);
        this.cmbNature.TabIndex = 5;
        // 
        // lblParent
        // 
        this.lblParent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblParent.Font = new System.Drawing.Font("Tahoma", 10F);
        this.lblParent.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.lblParent.Location = new System.Drawing.Point(349, 138);
        this.lblParent.Name = "lblParent";
        this.lblParent.Size = new System.Drawing.Size(114, 44);
        this.lblParent.TabIndex = 6;
        this.lblParent.Text = "الحساب الأب:";
        this.lblParent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // cmbParent
        // 
        this.cmbParent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbParent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbParent.Font = new System.Drawing.Font("Tahoma", 10F);
        this.cmbParent.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.cmbParent.FormattingEnabled = true;
        this.cmbParent.Location = new System.Drawing.Point(6, 147);
        this.cmbParent.Margin = new System.Windows.Forms.Padding(0, 9, 0, 9);
        this.cmbParent.Name = "cmbParent";
        this.cmbParent.Size = new System.Drawing.Size(337, 24);
        this.cmbParent.TabIndex = 7;
        // 
        // chkIsLeaf
        // 
        this.chkIsLeaf.Dock = System.Windows.Forms.DockStyle.Fill;
        this.chkIsLeaf.Font = new System.Drawing.Font("Tahoma", 10F);
        this.chkIsLeaf.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.chkIsLeaf.Location = new System.Drawing.Point(6, 185);
        this.chkIsLeaf.Name = "chkIsLeaf";
        this.chkIsLeaf.Size = new System.Drawing.Size(337, 41);
        this.chkIsLeaf.TabIndex = 8;
        this.chkIsLeaf.Text = "حساب فرعي (يقبل الترحيل)";
        this.chkIsLeaf.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.chkIsLeaf.UseVisualStyleBackColor = true;
        // 
        // lblDescription
        // 
        this.lblDescription.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblDescription.Font = new System.Drawing.Font("Tahoma", 10F);
        this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.lblDescription.Location = new System.Drawing.Point(349, 226);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new System.Drawing.Size(114, 304);
        this.lblDescription.TabIndex = 9;
        this.lblDescription.Text = "الوصف:";
        this.lblDescription.TextAlign = System.Drawing.ContentAlignment.TopRight;
        // 
        // txtDescription
        // 
        this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtDescription.Font = new System.Drawing.Font("Tahoma", 10F);
        this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.txtDescription.Location = new System.Drawing.Point(6, 232);
        this.txtDescription.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.txtDescription.Multiline = true;
        this.txtDescription.Name = "txtDescription";
        this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDescription.Size = new System.Drawing.Size(337, 292);
        this.txtDescription.TabIndex = 10;
        // 
        // lblSelectedInfo
        // 
        this.lblSelectedInfo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSelectedInfo.Font = new System.Drawing.Font("Tahoma", 9F);
        this.lblSelectedInfo.ForeColor = System.Drawing.Color.FromArgb(90, 100, 110);
        this.lblSelectedInfo.Location = new System.Drawing.Point(9, 530);
        this.lblSelectedInfo.Name = "lblSelectedInfo";
        this.lblSelectedInfo.Size = new System.Drawing.Size(526, 46);
        this.lblSelectedInfo.TabIndex = 11;
        this.lblSelectedInfo.Text = "اختر حساباً من الشجرة لعرضه وتعديله، أو اضغط «جديد» لإضافة حساب.";
        this.lblSelectedInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // btnSave
        // 
        this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnSave.Location = new System.Drawing.Point(6, 588);
        this.btnSave.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(337, 40);
        this.btnSave.TabIndex = 12;
        this.btnSave.Text = "حفظ";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // frmAccounts
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        this.ClientSize = new System.Drawing.Size(1150, 700);
        this.Controls.Add(this.splitMain);
        this.Controls.Add(this.lblMode);
        this.MinimumSize = new System.Drawing.Size(1000, 620);
        this.Name = "frmAccounts";
        this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "شجرة الحسابات";
        this.Load += new System.EventHandler(this.frmAccounts_Load);
        this.splitMain.Panel1.ResumeLayout(false);
        this.splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
        this.splitMain.ResumeLayout(false);
        this.gbTree.ResumeLayout(false);
        this.gbTree.PerformLayout();
        this.pnlActions.ResumeLayout(false);
        this.pnlActions.PerformLayout();
        this.gbEditor.ResumeLayout(false);
        this.gbEditor.PerformLayout();
        this.tlpEditor.ResumeLayout(false);
        this.tlpEditor.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Label lblMode = null!;
    private System.Windows.Forms.SplitContainer splitMain = null!;
    private System.Windows.Forms.GroupBox gbTree = null!;
    private System.Windows.Forms.TreeView tvAccounts = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlActions = null!;
    private System.Windows.Forms.CheckBox chkShowInactive = null!;
    private System.Windows.Forms.Button btnRefresh = null!;
    private System.Windows.Forms.Button btnNew = null!;
    private System.Windows.Forms.Button btnDeactivate = null!;
    private System.Windows.Forms.Button btnActivate = null!;
    private System.Windows.Forms.GroupBox gbEditor = null!;
    private System.Windows.Forms.TableLayoutPanel tlpEditor = null!;
    private System.Windows.Forms.Label lblCode = null!;
    private System.Windows.Forms.TextBox txtCode = null!;
    private System.Windows.Forms.Label lblName = null!;
    private System.Windows.Forms.TextBox txtName = null!;
    private System.Windows.Forms.Label lblNature = null!;
    private System.Windows.Forms.ComboBox cmbNature = null!;
    private System.Windows.Forms.Label lblParent = null!;
    private System.Windows.Forms.ComboBox cmbParent = null!;
    private System.Windows.Forms.CheckBox chkIsLeaf = null!;
    private System.Windows.Forms.Label lblDescription = null!;
    private System.Windows.Forms.TextBox txtDescription = null!;
    private System.Windows.Forms.Label lblSelectedInfo = null!;
    private System.Windows.Forms.Button btnSave = null!;
}
