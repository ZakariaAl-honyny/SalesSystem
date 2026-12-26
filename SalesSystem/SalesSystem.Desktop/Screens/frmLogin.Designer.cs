namespace SalesSystem.Desktop.Screens
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            gbLogin = new GroupBox();
            btnClose = new Button();
            lblUser = new Label();
            lblUserReq = new Label();
            cmbUsers = new ComboBox();
            lblPassword = new Label();
            lblPasswordReq = new Label();
            txtPassword = new TextBox();
            lblMockHint = new Label();
            btnLogin = new Button();
            lblError = new Label();
            lblErrorCode = new Label();
            errorProvider1 = new ErrorProvider(components);
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            gbLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(14, 165, 103);
            lblTitle.Font = new Font("Tahoma", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, -1);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(686, 67);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "برنامج إدارة المبيعات";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbLogin
            // 
            gbLogin.BackColor = Color.FromArgb(170, 220, 170);
            gbLogin.Controls.Add(btnClose);
            gbLogin.Controls.Add(lblUser);
            gbLogin.Controls.Add(lblUserReq);
            gbLogin.Controls.Add(cmbUsers);
            gbLogin.Controls.Add(lblPassword);
            gbLogin.Controls.Add(lblPasswordReq);
            gbLogin.Controls.Add(txtPassword);
            gbLogin.Controls.Add(lblMockHint);
            gbLogin.Controls.Add(btnLogin);
            gbLogin.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbLogin.ForeColor = Color.FromArgb(33, 37, 41);
            gbLogin.Location = new Point(58, 132);
            gbLogin.Margin = new Padding(4, 5, 4, 5);
            gbLogin.Name = "gbLogin";
            gbLogin.Padding = new Padding(8);
            gbLogin.Size = new Size(570, 236);
            gbLogin.TabIndex = 1;
            gbLogin.TabStop = false;
            gbLogin.Text = "تسجيل الدخول";
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(77, 159);
            btnClose.MaximumSize = new Size(0, 35);
            btnClose.MinimumSize = new Size(0, 35);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(12, 0, 12, 0);
            btnClose.Size = new Size(177, 35);
            btnClose.TabIndex = 22;
            btnClose.TabStop = false;
            btnClose.Text = "🚪 خروج (Esc)";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Tahoma", 10F);
            lblUser.ForeColor = Color.FromArgb(33, 37, 41);
            lblUser.Location = new Point(398, 41);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(105, 24);
            lblUser.TabIndex = 0;
            lblUser.Text = "المستخدم:";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUserReq
            // 
            lblUserReq.AutoSize = true;
            lblUserReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblUserReq.ForeColor = Color.Red;
            lblUserReq.Location = new Point(380, 41);
            lblUserReq.Name = "lblUserReq";
            lblUserReq.Size = new Size(23, 24);
            lblUserReq.TabIndex = 20;
            lblUserReq.Text = "*";
            // 
            // cmbUsers
            // 
            cmbUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbUsers.BackColor = Color.White;
            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.FlatStyle = FlatStyle.Flat;
            cmbUsers.Font = new Font("Tahoma", 10F);
            cmbUsers.Location = new Point(77, 41);
            cmbUsers.Margin = new Padding(4, 5, 4, 5);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.Size = new Size(300, 32);
            cmbUsers.TabIndex = 1;
            cmbUsers.SelectedIndexChanged += cmbUsers_SelectedIndexChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Tahoma", 10F);
            lblPassword.ForeColor = Color.FromArgb(33, 37, 41);
            lblPassword.Location = new Point(398, 93);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(109, 24);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "كلمة المرور:";
            lblPassword.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPasswordReq
            // 
            lblPasswordReq.AutoSize = true;
            lblPasswordReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblPasswordReq.ForeColor = Color.Red;
            lblPasswordReq.Location = new Point(380, 93);
            lblPasswordReq.Name = "lblPasswordReq";
            lblPasswordReq.Size = new Size(23, 24);
            lblPasswordReq.TabIndex = 21;
            lblPasswordReq.Text = "*";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.BackColor = Color.White;
            txtPassword.Font = new Font("Tahoma", 10F);
            txtPassword.Location = new Point(77, 83);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.MaxLength = 128;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 32);
            txtPassword.TabIndex = 3;
            txtPassword.TextAlign = HorizontalAlignment.Center;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;
            txtPassword.KeyPress += txtPassword_KeyPress;
            // 
            // lblMockHint
            // 
            lblMockHint.Font = new Font("Tahoma", 9F);
            lblMockHint.ForeColor = Color.FromArgb(33, 37, 41);
            lblMockHint.Location = new Point(44, 130);
            lblMockHint.Margin = new Padding(4, 0, 4, 0);
            lblMockHint.Name = "lblMockHint";
            lblMockHint.Size = new Size(478, 24);
            lblMockHint.TabIndex = 4;
            lblMockHint.Text = "وضع التجربة: كلمة المرور لكل الحسابات هي 123456 — لا قاعدة بيانات.";
            lblMockHint.TextAlign = ContentAlignment.MiddleCenter;
            lblMockHint.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.AutoSize = true;
            btnLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogin.BackColor = Color.FromArgb(14, 165, 103);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(14, 165, 103);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(261, 159);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.MaximumSize = new Size(0, 35);
            btnLogin.MinimumSize = new Size(0, 35);
            btnLogin.Name = "btnLogin";
            btnLogin.Padding = new Padding(12, 0, 12, 0);
            btnLogin.Size = new Size(213, 35);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "🔑 تسجيل دخول  ";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblError
            // 
            lblError.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(220, 53, 69);
            lblError.Location = new Point(0, 382);
            lblError.Margin = new Padding(4, 0, 4, 0);
            lblError.Name = "lblError";
            lblError.Size = new Size(686, 46);
            lblError.TabIndex = 2;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            // 
            // lblErrorCode
            // 
            lblErrorCode.Font = new Font("Tahoma", 8F);
            lblErrorCode.ForeColor = Color.FromArgb(108, 117, 125);
            lblErrorCode.Location = new Point(0, 426);
            lblErrorCode.Name = "lblErrorCode";
            lblErrorCode.Size = new Size(686, 22);
            lblErrorCode.TabIndex = 3;
            lblErrorCode.TextAlign = ContentAlignment.MiddleCenter;
            lblErrorCode.Visible = false;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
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
            tlpRoot.Size = new Size(686, 470);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(lblErrorCode);
            pnlContent.Controls.Add(lblError);
            pnlContent.Controls.Add(gbLogin);
            pnlContent.Controls.Add(lblTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(686, 470);
            pnlContent.TabIndex = 0;
            // 
            // frmLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(686, 470);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmLogin";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول";
            gbLogin.ResumeLayout(false);
            gbLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbLogin;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblMockHint;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblErrorCode;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
        private System.Windows.Forms.Label lblUserReq;
        private System.Windows.Forms.Label lblPasswordReq;
        private Button btnClose;
    }
}
