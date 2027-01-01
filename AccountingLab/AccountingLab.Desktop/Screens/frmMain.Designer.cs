#nullable enable
namespace AccountingLab.Desktop.Screens;

partial class frmMain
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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblHint = new System.Windows.Forms.Label();
        this.tlpButtons = new System.Windows.Forms.TableLayoutPanel();
        this.btnAccounts = new System.Windows.Forms.Button();
        this.btnEntries = new System.Windows.Forms.Button();
        this.btnTrial = new System.Windows.Forms.Button();
        this.btnGeneralLedger = new System.Windows.Forms.Button();
        this.tlpButtons.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.BackColor = System.Drawing.Color.FromArgb(14, 110, 90);
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblTitle.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(800, 60);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "نظام المحاسبة التعليمي";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblHint
        // 
        this.lblHint.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblHint.Font = new System.Drawing.Font("Tahoma", 12F);
        this.lblHint.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
        this.lblHint.Location = new System.Drawing.Point(0, 60);
        this.lblHint.Name = "lblHint";
        this.lblHint.Size = new System.Drawing.Size(800, 48);
        this.lblHint.TabIndex = 1;
        this.lblHint.Text = "اختر الشاشة التي تريد التعلّم منها:";
        this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // tlpButtons
        // 
        this.tlpButtons.ColumnCount = 2;
        this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpButtons.Controls.Add(this.btnAccounts, 0, 0);
        this.tlpButtons.Controls.Add(this.btnEntries, 1, 0);
        this.tlpButtons.Controls.Add(this.btnTrial, 0, 1);
        this.tlpButtons.Controls.Add(this.btnGeneralLedger, 1, 1);
        this.tlpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpButtons.Location = new System.Drawing.Point(0, 108);
        this.tlpButtons.Name = "tlpButtons";
        this.tlpButtons.Padding = new System.Windows.Forms.Padding(24);
        this.tlpButtons.RowCount = 2;
        this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpButtons.Size = new System.Drawing.Size(800, 412);
        this.tlpButtons.TabIndex = 2;
        // 
        // btnAccounts
        // 
        this.btnAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnAccounts.Location = new System.Drawing.Point(32, 32);
        this.btnAccounts.Margin = new System.Windows.Forms.Padding(8);
        this.btnAccounts.Name = "btnAccounts";
        this.btnAccounts.Size = new System.Drawing.Size(360, 166);
        this.btnAccounts.TabIndex = 0;
        this.btnAccounts.Text = "شجرة الحسابات";
        this.btnAccounts.UseVisualStyleBackColor = true;
        this.btnAccounts.Click += new System.EventHandler(this.btnAccounts_Click);
        // 
        // btnEntries
        // 
        this.btnEntries.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnEntries.Location = new System.Drawing.Point(408, 32);
        this.btnEntries.Margin = new System.Windows.Forms.Padding(8);
        this.btnEntries.Name = "btnEntries";
        this.btnEntries.Size = new System.Drawing.Size(360, 166);
        this.btnEntries.TabIndex = 1;
        this.btnEntries.Text = "القيود اليومية";
        this.btnEntries.UseVisualStyleBackColor = true;
        this.btnEntries.Click += new System.EventHandler(this.btnEntries_Click);
        // 
        // btnTrial
        // 
        this.btnTrial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnTrial.Location = new System.Drawing.Point(32, 214);
        this.btnTrial.Margin = new System.Windows.Forms.Padding(8);
        this.btnTrial.Name = "btnTrial";
        this.btnTrial.Size = new System.Drawing.Size(360, 166);
        this.btnTrial.TabIndex = 2;
        this.btnTrial.Text = "ميزان المراجعة";
        this.btnTrial.UseVisualStyleBackColor = true;
        this.btnTrial.Click += new System.EventHandler(this.btnTrial_Click);
        // 
        // btnGeneralLedger
        // 
        this.btnGeneralLedger.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnGeneralLedger.Location = new System.Drawing.Point(408, 214);
        this.btnGeneralLedger.Margin = new System.Windows.Forms.Padding(8);
        this.btnGeneralLedger.Name = "btnGeneralLedger";
        this.btnGeneralLedger.Size = new System.Drawing.Size(360, 166);
        this.btnGeneralLedger.TabIndex = 3;
        this.btnGeneralLedger.Text = "دفتر الأستاذ";
        this.btnGeneralLedger.UseVisualStyleBackColor = true;
        this.btnGeneralLedger.Click += new System.EventHandler(this.btnGeneralLedger_Click);
        // 
        // frmMain
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        this.ClientSize = new System.Drawing.Size(800, 520);
        this.Controls.Add(this.tlpButtons);
        this.Controls.Add(this.lblHint);
        this.Controls.Add(this.lblTitle);
        this.MinimumSize = new System.Drawing.Size(700, 460);
        this.Name = "frmMain";
        this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "AccountingLab — تعلّم المحاسبة بالبرمجة";
        this.tlpButtons.ResumeLayout(false);
        this.tlpButtons.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblHint = null!;
    private System.Windows.Forms.TableLayoutPanel tlpButtons = null!;
    private System.Windows.Forms.Button btnAccounts = null!;
    private System.Windows.Forms.Button btnEntries = null!;
    private System.Windows.Forms.Button btnTrial = null!;
    private System.Windows.Forms.Button btnGeneralLedger = null!;
}
