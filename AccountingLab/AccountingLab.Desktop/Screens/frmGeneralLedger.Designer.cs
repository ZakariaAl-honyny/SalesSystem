#nullable enable
namespace AccountingLab.Desktop.Screens;

partial class frmGeneralLedger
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
        this.lblTitle = new Label();
        this.pnlFilter = new Panel();
        this.lblAccount = new Label();
        this.cboAccount = new ComboBox();
        this.lblFrom = new Label();
        this.dtpFrom = new DateTimePicker();
        this.lblTo = new Label();
        this.dtpTo = new DateTimePicker();
        this.btnShow = new Button();
        this.dgvStatement = new DataGridView();
        this.colDate = new DataGridViewTextBoxColumn();
        this.colEntryNumber = new DataGridViewTextBoxColumn();
        this.colDescription = new DataGridViewTextBoxColumn();
        this.colDebit = new DataGridViewTextBoxColumn();
        this.colCredit = new DataGridViewTextBoxColumn();
        this.colRunningDebit = new DataGridViewTextBoxColumn();
        this.colRunningCredit = new DataGridViewTextBoxColumn();
        this.pnlSummary = new Panel();
        this.lblAccountInfo = new Label();
        this.lblOpening = new Label();
        this.lblPeriod = new Label();
        this.lblClosing = new Label();
        this.lblMessage = new Label();
        this.pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvStatement)).BeginInit();
        this.pnlSummary.SuspendLayout();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.FromArgb(14, 110, 90);
        this.lblTitle.Dock = DockStyle.Top;
        this.lblTitle.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.White;
        this.lblTitle.Location = new Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(1020, 36);
        this.lblTitle.TabIndex = 3;
        this.lblTitle.Text = "دفتر الأستاذ — كشف الحساب";
        this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        //
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.btnShow);
        this.pnlFilter.Controls.Add(this.dtpTo);
        this.pnlFilter.Controls.Add(this.lblTo);
        this.pnlFilter.Controls.Add(this.dtpFrom);
        this.pnlFilter.Controls.Add(this.lblFrom);
        this.pnlFilter.Controls.Add(this.cboAccount);
        this.pnlFilter.Controls.Add(this.lblAccount);
        this.pnlFilter.Dock = DockStyle.Top;
        this.pnlFilter.Location = new Point(0, 36);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Padding = new Padding(10, 6, 10, 6);
        this.pnlFilter.Size = new Size(1020, 72);
        this.pnlFilter.TabIndex = 2;
        //
        // lblAccount
        //
        this.lblAccount.Location = new Point(12, 28);
        this.lblAccount.Name = "lblAccount";
        this.lblAccount.Size = new Size(70, 24);
        this.lblAccount.TabIndex = 0;
        this.lblAccount.Text = "الحساب:";
        this.lblAccount.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cboAccount
        //
        this.cboAccount.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboAccount.FormattingEnabled = true;
        this.cboAccount.Location = new Point(86, 26);
        this.cboAccount.Name = "cboAccount";
        this.cboAccount.Size = new Size(280, 27);
        this.cboAccount.TabIndex = 1;
        //
        // lblFrom
        //
        this.lblFrom.Location = new Point(380, 28);
        this.lblFrom.Name = "lblFrom";
        this.lblFrom.Size = new Size(44, 24);
        this.lblFrom.TabIndex = 2;
        this.lblFrom.Text = "من:";
        this.lblFrom.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpFrom
        //
        this.dtpFrom.CustomFormat = "yyyy/MM/dd";
        this.dtpFrom.Format = DateTimePickerFormat.Custom;
        this.dtpFrom.Location = new Point(428, 26);
        this.dtpFrom.Name = "dtpFrom";
        this.dtpFrom.Size = new Size(120, 27);
        this.dtpFrom.TabIndex = 3;
        //
        // lblTo
        //
        this.lblTo.Location = new Point(560, 28);
        this.lblTo.Name = "lblTo";
        this.lblTo.Size = new Size(44, 24);
        this.lblTo.TabIndex = 4;
        this.lblTo.Text = "إلى:";
        this.lblTo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpTo
        //
        this.dtpTo.CustomFormat = "yyyy/MM/dd";
        this.dtpTo.Format = DateTimePickerFormat.Custom;
        this.dtpTo.Location = new Point(608, 26);
        this.dtpTo.Name = "dtpTo";
        this.dtpTo.Size = new Size(120, 27);
        this.dtpTo.TabIndex = 5;
        //
        // btnShow
        //
        this.btnShow.Location = new Point(744, 24);
        this.btnShow.Name = "btnShow";
        this.btnShow.Size = new Size(120, 32);
        this.btnShow.TabIndex = 6;
        this.btnShow.Text = "عرض";
        this.btnShow.UseVisualStyleBackColor = true;
        this.btnShow.Click += new EventHandler(this.btnShow_Click);
        //
        // dgvStatement
        //
        this.dgvStatement.AllowUserToAddRows = false;
        this.dgvStatement.AllowUserToDeleteRows = false;
        this.dgvStatement.AllowUserToResizeRows = false;
        this.dgvStatement.AutoGenerateColumns = false;
        this.dgvStatement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvStatement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvStatement.Columns.AddRange(new DataGridViewColumn[] {
            this.colDate,
            this.colEntryNumber,
            this.colDescription,
            this.colDebit,
            this.colCredit,
            this.colRunningDebit,
            this.colRunningCredit});
        this.dgvStatement.Dock = DockStyle.Fill;
        this.dgvStatement.Location = new Point(0, 108);
        this.dgvStatement.MultiSelect = false;
        this.dgvStatement.Name = "dgvStatement";
        this.dgvStatement.ReadOnly = true;
        this.dgvStatement.RowHeadersVisible = false;
        this.dgvStatement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvStatement.Size = new Size(1020, 376);
        this.dgvStatement.TabIndex = 1;
        //
        // colDate
        //
        this.colDate.FillWeight = 85F;
        this.colDate.HeaderText = "التاريخ";
        this.colDate.MinimumWidth = 90;
        this.colDate.Name = "colDate";
        this.colDate.ReadOnly = true;
        this.colDate.Width = 100;
        //
        // colEntryNumber
        //
        this.colEntryNumber.FillWeight = 80F;
        this.colEntryNumber.HeaderText = "رقم القيد";
        this.colEntryNumber.MinimumWidth = 80;
        this.colEntryNumber.Name = "colEntryNumber";
        this.colEntryNumber.ReadOnly = true;
        this.colEntryNumber.Width = 95;
        //
        // colDescription
        //
        this.colDescription.FillWeight = 200F;
        this.colDescription.HeaderText = "الوصف";
        this.colDescription.MinimumWidth = 180;
        this.colDescription.Name = "colDescription";
        this.colDescription.ReadOnly = true;
        this.colDescription.Width = 260;
        //
        // colDebit
        //
        this.colDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colDebit.FillWeight = 90F;
        this.colDebit.HeaderText = "مدين";
        this.colDebit.MinimumWidth = 90;
        this.colDebit.Name = "colDebit";
        this.colDebit.ReadOnly = true;
        this.colDebit.Width = 110;
        //
        // colCredit
        //
        this.colCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colCredit.FillWeight = 90F;
        this.colCredit.HeaderText = "دائن";
        this.colCredit.MinimumWidth = 90;
        this.colCredit.Name = "colCredit";
        this.colCredit.ReadOnly = true;
        this.colCredit.Width = 110;
        //
        // colRunningDebit
        //
        this.colRunningDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colRunningDebit.FillWeight = 100F;
        this.colRunningDebit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colRunningDebit.HeaderText = "رصيد جارٍ مدين";
        this.colRunningDebit.MinimumWidth = 110;
        this.colRunningDebit.Name = "colRunningDebit";
        this.colRunningDebit.ReadOnly = true;
        this.colRunningDebit.Width = 130;
        //
        // colRunningCredit
        //
        this.colRunningCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colRunningCredit.FillWeight = 100F;
        this.colRunningCredit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colRunningCredit.HeaderText = "رصيد جارٍ دائن";
        this.colRunningCredit.MinimumWidth = 110;
        this.colRunningCredit.Name = "colRunningCredit";
        this.colRunningCredit.ReadOnly = true;
        this.colRunningCredit.Width = 130;
        //
        // pnlSummary
        //
        this.pnlSummary.Controls.Add(this.lblAccountInfo);
        this.pnlSummary.Controls.Add(this.lblOpening);
        this.pnlSummary.Controls.Add(this.lblPeriod);
        this.pnlSummary.Controls.Add(this.lblClosing);
        this.pnlSummary.Controls.Add(this.lblMessage);
        this.pnlSummary.Dock = DockStyle.Bottom;
        this.pnlSummary.Location = new Point(0, 484);
        this.pnlSummary.Name = "pnlSummary";
        this.pnlSummary.Padding = new Padding(10, 6, 10, 6);
        this.pnlSummary.Size = new Size(1020, 136);
        this.pnlSummary.TabIndex = 0;
        //
        // lblAccountInfo
        //
        this.lblAccountInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.lblAccountInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        this.lblAccountInfo.Location = new Point(12, 8);
        this.lblAccountInfo.Name = "lblAccountInfo";
        this.lblAccountInfo.Size = new Size(996, 24);
        this.lblAccountInfo.TabIndex = 0;
        this.lblAccountInfo.Text = "الحساب: —";
        this.lblAccountInfo.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblOpening
        //
        this.lblOpening.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.lblOpening.Location = new Point(12, 32);
        this.lblOpening.Name = "lblOpening";
        this.lblOpening.Size = new Size(996, 22);
        this.lblOpening.TabIndex = 1;
        this.lblOpening.Text = "رصيد افتتاحي: مدين 0.00 / دائن 0.00";
        this.lblOpening.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblPeriod
        //
        this.lblPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.lblPeriod.Location = new Point(12, 54);
        this.lblPeriod.Name = "lblPeriod";
        this.lblPeriod.Size = new Size(996, 22);
        this.lblPeriod.TabIndex = 2;
        this.lblPeriod.Text = "حركة الفترة: مدين 0.00 / دائن 0.00";
        this.lblPeriod.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblClosing
        //
        this.lblClosing.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.lblClosing.Location = new Point(12, 76);
        this.lblClosing.Name = "lblClosing";
        this.lblClosing.Size = new Size(996, 22);
        this.lblClosing.TabIndex = 3;
        this.lblClosing.Text = "رصيد ختامي: مدين 0.00 / دائن 0.00";
        this.lblClosing.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblMessage
        //
        this.lblMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.lblMessage.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        this.lblMessage.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblMessage.Location = new Point(12, 100);
        this.lblMessage.Name = "lblMessage";
        this.lblMessage.Size = new Size(996, 24);
        this.lblMessage.TabIndex = 4;
        this.lblMessage.Text = "";
        this.lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        //
        // frmGeneralLedger
        //
        this.ClientSize = new Size(1020, 620);
        this.Controls.Add(this.dgvStatement);
        this.Controls.Add(this.pnlSummary);
        this.Controls.Add(this.pnlFilter);
        this.Controls.Add(this.lblTitle);
        this.Font = new Font("Tahoma", 10F);
        this.MinimumSize = new Size(820, 480);
        this.Name = "frmGeneralLedger";
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "دفتر الأستاذ — كشف الحساب";
        this.Load += new EventHandler(this.frmGeneralLedger_Load);
        this.AutoScaleMode = AutoScaleMode.None;
        this.pnlFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvStatement)).EndInit();
        this.pnlSummary.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private Label lblTitle = null!;
    private Panel pnlFilter = null!;
    private Label lblAccount = null!;
    private ComboBox cboAccount = null!;
    private Label lblFrom = null!;
    private DateTimePicker dtpFrom = null!;
    private Label lblTo = null!;
    private DateTimePicker dtpTo = null!;
    private Button btnShow = null!;
    private DataGridView dgvStatement = null!;
    private DataGridViewTextBoxColumn colDate = null!;
    private DataGridViewTextBoxColumn colEntryNumber = null!;
    private DataGridViewTextBoxColumn colDescription = null!;
    private DataGridViewTextBoxColumn colDebit = null!;
    private DataGridViewTextBoxColumn colCredit = null!;
    private DataGridViewTextBoxColumn colRunningDebit = null!;
    private DataGridViewTextBoxColumn colRunningCredit = null!;
    private Panel pnlSummary = null!;
    private Label lblAccountInfo = null!;
    private Label lblOpening = null!;
    private Label lblPeriod = null!;
    private Label lblClosing = null!;
    private Label lblMessage = null!;
}
