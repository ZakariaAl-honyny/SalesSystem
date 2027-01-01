#nullable enable
namespace AccountingLab.Desktop.Screens;

partial class frmTrialBalance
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
        this.lblFrom = new Label();
        this.dtpFrom = new DateTimePicker();
        this.lblTo = new Label();
        this.dtpTo = new DateTimePicker();
        this.btnShow = new Button();
        this.dgvTrial = new DataGridView();
        this.colCode = new DataGridViewTextBoxColumn();
        this.colName = new DataGridViewTextBoxColumn();
        this.colOpeningDebit = new DataGridViewTextBoxColumn();
        this.colOpeningCredit = new DataGridViewTextBoxColumn();
        this.colPeriodDebit = new DataGridViewTextBoxColumn();
        this.colPeriodCredit = new DataGridViewTextBoxColumn();
        this.colClosingDebit = new DataGridViewTextBoxColumn();
        this.colClosingCredit = new DataGridViewTextBoxColumn();
        this.pnlSummary = new Panel();
        this.lblTotals = new Label();
        this.lblBalanced = new Label();
        this.pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvTrial)).BeginInit();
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
        this.lblTitle.Size = new Size(1050, 36);
        this.lblTitle.TabIndex = 3;
        this.lblTitle.Text = "ميزان المراجعة";
        this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        //
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.btnShow);
        this.pnlFilter.Controls.Add(this.dtpTo);
        this.pnlFilter.Controls.Add(this.lblTo);
        this.pnlFilter.Controls.Add(this.dtpFrom);
        this.pnlFilter.Controls.Add(this.lblFrom);
        this.pnlFilter.Dock = DockStyle.Top;
        this.pnlFilter.Location = new Point(0, 36);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Padding = new Padding(10, 6, 10, 6);
        this.pnlFilter.Size = new Size(1050, 72);
        this.pnlFilter.TabIndex = 2;
        //
        // lblFrom
        //
        this.lblFrom.Location = new Point(16, 28);
        this.lblFrom.Name = "lblFrom";
        this.lblFrom.Size = new Size(44, 24);
        this.lblFrom.TabIndex = 0;
        this.lblFrom.Text = "من:";
        this.lblFrom.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpFrom
        //
        this.dtpFrom.CustomFormat = "yyyy/MM/dd";
        this.dtpFrom.Format = DateTimePickerFormat.Custom;
        this.dtpFrom.Location = new Point(64, 26);
        this.dtpFrom.Name = "dtpFrom";
        this.dtpFrom.Size = new Size(120, 27);
        this.dtpFrom.TabIndex = 1;
        this.dtpFrom.ValueChanged += new EventHandler(this.dtpFrom_ValueChanged);
        //
        // lblTo
        //
        this.lblTo.Location = new Point(200, 28);
        this.lblTo.Name = "lblTo";
        this.lblTo.Size = new Size(44, 24);
        this.lblTo.TabIndex = 2;
        this.lblTo.Text = "إلى:";
        this.lblTo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpTo
        //
        this.dtpTo.CustomFormat = "yyyy/MM/dd";
        this.dtpTo.Format = DateTimePickerFormat.Custom;
        this.dtpTo.Location = new Point(248, 26);
        this.dtpTo.Name = "dtpTo";
        this.dtpTo.Size = new Size(120, 27);
        this.dtpTo.TabIndex = 3;
        this.dtpTo.ValueChanged += new EventHandler(this.dtpTo_ValueChanged);
        //
        // btnShow
        //
        this.btnShow.Location = new Point(392, 24);
        this.btnShow.Name = "btnShow";
        this.btnShow.Size = new Size(120, 32);
        this.btnShow.TabIndex = 4;
        this.btnShow.Text = "عرض";
        this.btnShow.UseVisualStyleBackColor = true;
        this.btnShow.Click += new EventHandler(this.btnShow_Click);
        //
        // dgvTrial
        //
        this.dgvTrial.AllowUserToAddRows = false;
        this.dgvTrial.AllowUserToDeleteRows = false;
        this.dgvTrial.AllowUserToResizeRows = false;
        this.dgvTrial.AutoGenerateColumns = false;
        this.dgvTrial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvTrial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvTrial.Columns.AddRange(new DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colOpeningDebit,
            this.colOpeningCredit,
            this.colPeriodDebit,
            this.colPeriodCredit,
            this.colClosingDebit,
            this.colClosingCredit});
        this.dgvTrial.Dock = DockStyle.Fill;
        this.dgvTrial.Location = new Point(0, 108);
        this.dgvTrial.MultiSelect = false;
        this.dgvTrial.Name = "dgvTrial";
        this.dgvTrial.ReadOnly = true;
        this.dgvTrial.RowHeadersVisible = false;
        this.dgvTrial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvTrial.Size = new Size(1050, 486);
        this.dgvTrial.TabIndex = 1;
        //
        // colCode
        //
        this.colCode.DataPropertyName = "AccountCode";
        this.colCode.FillWeight = 70F;
        this.colCode.HeaderText = "كود الحساب";
        this.colCode.MinimumWidth = 90;
        this.colCode.Name = "colCode";
        this.colCode.ReadOnly = true;
        this.colCode.Width = 110;
        //
        // colName
        //
        this.colName.DataPropertyName = "AccountName";
        this.colName.FillWeight = 120F;
        this.colName.HeaderText = "اسم الحساب";
        this.colName.MinimumWidth = 140;
        this.colName.Name = "colName";
        this.colName.ReadOnly = true;
        this.colName.Width = 220;
        //
        // colOpeningDebit
        //
        this.colOpeningDebit.DataPropertyName = "OpeningDebit";
        this.colOpeningDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colOpeningDebit.DefaultCellStyle.Format = "N2";
        this.colOpeningDebit.FillWeight = 100F;
        this.colOpeningDebit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colOpeningDebit.HeaderText = "رصيد افتتاحي مدين";
        this.colOpeningDebit.MinimumWidth = 120;
        this.colOpeningDebit.Name = "colOpeningDebit";
        this.colOpeningDebit.ReadOnly = true;
        this.colOpeningDebit.Width = 130;
        //
        // colOpeningCredit
        //
        this.colOpeningCredit.DataPropertyName = "OpeningCredit";
        this.colOpeningCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colOpeningCredit.DefaultCellStyle.Format = "N2";
        this.colOpeningCredit.FillWeight = 100F;
        this.colOpeningCredit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colOpeningCredit.HeaderText = "رصيد افتتاحي دائن";
        this.colOpeningCredit.MinimumWidth = 120;
        this.colOpeningCredit.Name = "colOpeningCredit";
        this.colOpeningCredit.ReadOnly = true;
        this.colOpeningCredit.Width = 130;
        //
        // colPeriodDebit
        //
        this.colPeriodDebit.DataPropertyName = "PeriodDebit";
        this.colPeriodDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colPeriodDebit.DefaultCellStyle.Format = "N2";
        this.colPeriodDebit.FillWeight = 100F;
        this.colPeriodDebit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colPeriodDebit.HeaderText = "حركة الفترة مدين";
        this.colPeriodDebit.MinimumWidth = 120;
        this.colPeriodDebit.Name = "colPeriodDebit";
        this.colPeriodDebit.ReadOnly = true;
        this.colPeriodDebit.Width = 130;
        //
        // colPeriodCredit
        //
        this.colPeriodCredit.DataPropertyName = "PeriodCredit";
        this.colPeriodCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colPeriodCredit.DefaultCellStyle.Format = "N2";
        this.colPeriodCredit.FillWeight = 100F;
        this.colPeriodCredit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colPeriodCredit.HeaderText = "حركة الفترة دائن";
        this.colPeriodCredit.MinimumWidth = 120;
        this.colPeriodCredit.Name = "colPeriodCredit";
        this.colPeriodCredit.ReadOnly = true;
        this.colPeriodCredit.Width = 130;
        //
        // colClosingDebit
        //
        this.colClosingDebit.DataPropertyName = "ClosingDebit";
        this.colClosingDebit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colClosingDebit.DefaultCellStyle.Format = "N2";
        this.colClosingDebit.FillWeight = 100F;
        this.colClosingDebit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colClosingDebit.HeaderText = "رصيد ختامي مدين";
        this.colClosingDebit.MinimumWidth = 120;
        this.colClosingDebit.Name = "colClosingDebit";
        this.colClosingDebit.ReadOnly = true;
        this.colClosingDebit.Width = 130;
        //
        // colClosingCredit
        //
        this.colClosingCredit.DataPropertyName = "ClosingCredit";
        this.colClosingCredit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        this.colClosingCredit.DefaultCellStyle.Format = "N2";
        this.colClosingCredit.FillWeight = 100F;
        this.colClosingCredit.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
        this.colClosingCredit.HeaderText = "رصيد ختامي دائن";
        this.colClosingCredit.MinimumWidth = 120;
        this.colClosingCredit.Name = "colClosingCredit";
        this.colClosingCredit.ReadOnly = true;
        this.colClosingCredit.Width = 130;
        //
        // pnlSummary
        //
        this.pnlSummary.Controls.Add(this.lblTotals);
        this.pnlSummary.Controls.Add(this.lblBalanced);
        this.pnlSummary.Dock = DockStyle.Bottom;
        this.pnlSummary.Location = new Point(0, 594);
        this.pnlSummary.Name = "pnlSummary";
        this.pnlSummary.Padding = new Padding(10, 6, 10, 6);
        this.pnlSummary.Size = new Size(1050, 56);
        this.pnlSummary.TabIndex = 0;
        //
        // lblTotals
        //
        this.lblTotals.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.lblTotals.Location = new Point(12, 16);
        this.lblTotals.Name = "lblTotals";
        this.lblTotals.Size = new Size(726, 24);
        this.lblTotals.TabIndex = 0;
        this.lblTotals.Text = "الإجمالي — افتتاحي: مدين 0.00 / دائن 0.00 · حركة: مدين 0.00 / دائن 0.00 · ختامي: مدين 0.00 / دائن 0.00";
        this.lblTotals.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblBalanced
        //
        this.lblBalanced.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.lblBalanced.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        this.lblBalanced.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblBalanced.Location = new Point(746, 16);
        this.lblBalanced.Name = "lblBalanced";
        this.lblBalanced.Size = new Size(292, 24);
        this.lblBalanced.TabIndex = 1;
        this.lblBalanced.Text = "—";
        this.lblBalanced.TextAlign = ContentAlignment.MiddleLeft;
        //
        // frmTrialBalance
        //
        this.ClientSize = new Size(1050, 650);
        this.Controls.Add(this.dgvTrial);
        this.Controls.Add(this.pnlSummary);
        this.Controls.Add(this.pnlFilter);
        this.Controls.Add(this.lblTitle);
        this.Font = new Font("Tahoma", 10F);
        this.MinimumSize = new Size(900, 500);
        this.Name = "frmTrialBalance";
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "ميزان المراجعة";
        this.Load += new EventHandler(this.frmTrialBalance_Load);
        this.AutoScaleMode = AutoScaleMode.None;
        this.pnlFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvTrial)).EndInit();
        this.pnlSummary.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private Label lblTitle = null!;
    private Panel pnlFilter = null!;
    private Label lblFrom = null!;
    private DateTimePicker dtpFrom = null!;
    private Label lblTo = null!;
    private DateTimePicker dtpTo = null!;
    private Button btnShow = null!;
    private DataGridView dgvTrial = null!;
    private DataGridViewTextBoxColumn colCode = null!;
    private DataGridViewTextBoxColumn colName = null!;
    private DataGridViewTextBoxColumn colOpeningDebit = null!;
    private DataGridViewTextBoxColumn colOpeningCredit = null!;
    private DataGridViewTextBoxColumn colPeriodDebit = null!;
    private DataGridViewTextBoxColumn colPeriodCredit = null!;
    private DataGridViewTextBoxColumn colClosingDebit = null!;
    private DataGridViewTextBoxColumn colClosingCredit = null!;
    private Panel pnlSummary = null!;
    private Label lblTotals = null!;
    private Label lblBalanced = null!;
}
