namespace SalesSystem.Desktop.Screens.Users.Forms;

partial class frmPasswordChange
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblMode = new Label();
        gbPassword = new GroupBox();
        lblHint = new Label();
        lblCurrentPassword = new Label();
        lblCurrentPasswordReq = new Label();
        txtCurrentPassword = new TextBox();
        lblNewPassword = new Label();
        lblNewPasswordReq = new Label();
        txtNewPassword = new TextBox();
        lblConfirmPassword = new Label();
        lblConfirmPasswordReq = new Label();
        txtConfirmPassword = new TextBox();
        lblError = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnSave = new Button();
        btnClose = new Button();
        errorProvider = new ErrorProvider(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        gbPassword.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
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
        lblMode.Size = new Size(620, 46);
        lblMode.TabIndex = 0;
        lblMode.Text = "تغيير كلمة المرور";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbPassword
        // 
        gbPassword.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbPassword.Controls.Add(lblHint);
        gbPassword.Controls.Add(lblCurrentPassword);
        gbPassword.Controls.Add(lblCurrentPasswordReq);
        gbPassword.Controls.Add(txtCurrentPassword);
        gbPassword.Controls.Add(lblNewPassword);
        gbPassword.Controls.Add(lblNewPasswordReq);
        gbPassword.Controls.Add(txtNewPassword);
        gbPassword.Controls.Add(lblConfirmPassword);
        gbPassword.Controls.Add(lblConfirmPasswordReq);
        gbPassword.Controls.Add(txtConfirmPassword);
        gbPassword.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbPassword.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbPassword.Location = new Point(12, 141);
        gbPassword.Name = "gbPassword";
        gbPassword.Padding = new Padding(8);
        gbPassword.Size = new Size(596, 232);
        gbPassword.TabIndex = 1;
        gbPassword.TabStop = false;
        gbPassword.Text = "بيانات كلمة المرور";
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblHint.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblHint.Location = new Point(16, 28);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(316, 19);
        lblHint.TabIndex = 0;
        lblHint.Text = "يجب إدخال كلمة المرور الحالية لتأكيد التغيير.";
        lblHint.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblCurrentPassword
        // 
        lblCurrentPassword.AutoSize = true;
        lblCurrentPassword.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCurrentPassword.Location = new Point(390, 66);
        lblCurrentPassword.Name = "lblCurrentPassword";
        lblCurrentPassword.Size = new Size(186, 24);
        lblCurrentPassword.TabIndex = 1;
        lblCurrentPassword.Text = "كلمة المرور الحالية:";
        // 
        // lblCurrentPasswordReq
        // 
        lblCurrentPasswordReq.AutoSize = true;
        lblCurrentPasswordReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCurrentPasswordReq.ForeColor = System.Drawing.Color.Red;
        lblCurrentPasswordReq.Location = new Point(372, 66);
        lblCurrentPasswordReq.Name = "lblCurrentPasswordReq";
        lblCurrentPasswordReq.Size = new Size(23, 24);
        lblCurrentPasswordReq.TabIndex = 20;
        lblCurrentPasswordReq.Text = "*";
        // 
        // txtCurrentPassword
        // 
        txtCurrentPassword.BackColor = System.Drawing.Color.White;
        txtCurrentPassword.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtCurrentPassword.Location = new Point(94, 64);
        txtCurrentPassword.Name = "txtCurrentPassword";
        txtCurrentPassword.PasswordChar = '*';
        txtCurrentPassword.RightToLeft = RightToLeft.Yes;
        txtCurrentPassword.Size = new Size(286, 32);
        txtCurrentPassword.TabIndex = 2;
        txtCurrentPassword.TextChanged += _OnPasswordTextChanged;
        // 
        // lblNewPassword
        // 
        lblNewPassword.AutoSize = true;
        lblNewPassword.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblNewPassword.Location = new Point(390, 124);
        lblNewPassword.Name = "lblNewPassword";
        lblNewPassword.Size = new Size(193, 24);
        lblNewPassword.TabIndex = 3;
        lblNewPassword.Text = "كلمة المرور الجديدة:";
        // 
        // lblNewPasswordReq
        // 
        lblNewPasswordReq.AutoSize = true;
        lblNewPasswordReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblNewPasswordReq.ForeColor = System.Drawing.Color.Red;
        lblNewPasswordReq.Location = new Point(372, 124);
        lblNewPasswordReq.Name = "lblNewPasswordReq";
        lblNewPasswordReq.Size = new Size(23, 24);
        lblNewPasswordReq.TabIndex = 21;
        lblNewPasswordReq.Text = "*";
        // 
        // txtNewPassword
        // 
        txtNewPassword.BackColor = System.Drawing.Color.White;
        txtNewPassword.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtNewPassword.Location = new Point(94, 122);
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.PasswordChar = '*';
        txtNewPassword.RightToLeft = RightToLeft.Yes;
        txtNewPassword.Size = new Size(286, 32);
        txtNewPassword.TabIndex = 4;
        txtNewPassword.TextChanged += _OnPasswordTextChanged;
        // 
        // lblConfirmPassword
        // 
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblConfirmPassword.Location = new Point(390, 182);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(168, 24);
        lblConfirmPassword.TabIndex = 5;
        lblConfirmPassword.Text = "تأكيد كلمة المرور:";
        // 
        // lblConfirmPasswordReq
        // 
        lblConfirmPasswordReq.AutoSize = true;
        lblConfirmPasswordReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblConfirmPasswordReq.ForeColor = System.Drawing.Color.Red;
        lblConfirmPasswordReq.Location = new Point(372, 182);
        lblConfirmPasswordReq.Name = "lblConfirmPasswordReq";
        lblConfirmPasswordReq.Size = new Size(23, 24);
        lblConfirmPasswordReq.TabIndex = 22;
        lblConfirmPasswordReq.Text = "*";
        // 
        // txtConfirmPassword
        // 
        txtConfirmPassword.BackColor = System.Drawing.Color.White;
        txtConfirmPassword.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtConfirmPassword.Location = new Point(94, 180);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PasswordChar = '*';
        txtConfirmPassword.RightToLeft = RightToLeft.Yes;
        txtConfirmPassword.Size = new Size(286, 32);
        txtConfirmPassword.TabIndex = 6;
        txtConfirmPassword.TextChanged += _OnPasswordTextChanged;
        // 
        // lblError
        // 
        lblError.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblError.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(53), Convert.ToInt32(69));
        lblError.Location = new Point(12, 383);
        lblError.Name = "lblError";
        lblError.Size = new Size(596, 26);
        lblError.TabIndex = 3;
        lblError.TextAlign = ContentAlignment.MiddleCenter;
        lblError.Visible = false;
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
        gbToolbar.Size = new Size(620, 83);
        gbToolbar.TabIndex = 2;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(608, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSave.ForeColor = System.Drawing.Color.White;
        btnSave.Location = new Point(440, 12);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(160, 44);
        btnSave.TabIndex = 0;
        btnSave.Text = "💾 حفظ (F2)";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnClose
        // 
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(270, 12);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(160, 44);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إلغاء (Esc)";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 620F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.Controls.Add(pnlContent, 1, 0);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Margin = new Padding(0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.Padding = new Padding(0);
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(620, 430);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(gbPassword);
        pnlContent.Controls.Add(lblError);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(620, 430);
        pnlContent.TabIndex = 0;
        // 
        // frmPasswordChange
        // 
        AcceptButton = btnSave;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        CancelButton = btnClose;
        ClientSize = new Size(620, 430);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = true;
        MinimumSize = new Size(620, 430);
        MinimizeBox = true;
        Name = "frmPasswordChange";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "تغيير كلمة المرور";
        Load += frmPasswordChange_Load;
        gbPassword.ResumeLayout(false);
        gbPassword.PerformLayout();
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblMode;
    private GroupBox gbPassword;
    private Label lblHint;
    private Label lblCurrentPassword;
    private Label lblCurrentPasswordReq;
    private TextBox txtCurrentPassword;
    private Label lblNewPassword;
    private Label lblNewPasswordReq;
    private TextBox txtNewPassword;
    private Label lblConfirmPassword;
    private Label lblConfirmPasswordReq;
    private TextBox txtConfirmPassword;
    private Label lblError;
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private Button btnSave;
    private Button btnClose;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
