namespace SalesSystem.Desktop.Screens.Customers.Forms;

partial class frmCustomerStatement
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (components != null)
            {
                components.Dispose();
            }
            _boldFont?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        pnlHeader = new Panel();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFilter = new Panel();
        flowFilter = new FlowLayoutPanel();
        lblCustomerCaption = new Label();
        lblSelectedCustomer = new Label();
        txtCustomerId = new TextBox();
        btnPickCustomer = new Button();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        pnlStats = new Panel();
        flowCards = new FlowLayoutPanel();
        cardOpening = new Panel();
        cardOpeningAccent = new Label();
        cardOpeningTitle = new Label();
        cardOpeningValue = new Label();
        cardDebit = new Panel();
        cardDebitAccent = new Label();
        cardDebitTitle = new Label();
        cardDebitValue = new Label();
        cardCredit = new Panel();
        cardCreditAccent = new Label();
        cardCreditTitle = new Label();
        cardCreditValue = new Label();
        cardClosing = new Panel();
        cardClosingAccent = new Label();
        cardClosingTitle = new Label();
        cardClosingValue = new Label();
        lblAgingTitle = new Label();
        dgvAging = new DataGridView();
        pnlFooter = new Panel();
        lblRecordsLabel = new Label();
        lblRecordsCount = new Label();
        lblFooterLine = new Label();
        dgvStatement = new DataGridView();
        cmsStatement = new ContextMenuStrip(components);
        cmsStatementRefresh = new ToolStripMenuItem();
        cmsStatementClose = new ToolStripMenuItem();
        splitMain = new SplitContainer();
        lblNoData = new Label();
        tooltip = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlHeader.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFilter.SuspendLayout();
        flowFilter.SuspendLayout();
        pnlStats.SuspendLayout();
        flowCards.SuspendLayout();
        cardOpening.SuspendLayout();
        cardDebit.SuspendLayout();
        cardCredit.SuspendLayout();
        cardClosing.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAging).BeginInit();
        pnlFooter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStatement).BeginInit();
        cmsStatement.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlHeader.Controls.Add(lblMode);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(880, 56);
        pnlHeader.TabIndex = 0;
        // 
        // lblMode
        // 
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(880, 56);
        lblMode.TabIndex = 0;
        lblMode.Text = "كشف حساب عميل";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 56);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(880, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(868, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = System.Drawing.Color.White;
        btnRefresh.Location = new Point(716, 8);
        btnRefresh.Margin = new Padding(2, 8, 2, 8);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 0;
        btnRefresh.Text = "🔄 تحديث";
        tooltip.SetToolTip(btnRefresh, "تحديث كشف الحساب (F5)");
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(581, 8);
        btnClose.Margin = new Padding(2, 8, 2, 8);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(131, 35);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق";
        tooltip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFilter
        // 
        pnlFilter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFilter.Controls.Add(flowFilter);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Location = new Point(0, 139);
        pnlFilter.Name = "pnlFilter";
        pnlFilter.Size = new Size(880, 54);
        pnlFilter.TabIndex = 2;
        // 
        // flowFilter
        // 
        flowFilter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flowFilter.Controls.Add(lblCustomerCaption);
        flowFilter.Controls.Add(lblSelectedCustomer);
        flowFilter.Controls.Add(txtCustomerId);
        flowFilter.Controls.Add(btnPickCustomer);
        flowFilter.Controls.Add(lblFrom);
        flowFilter.Controls.Add(dtpFrom);
        flowFilter.Controls.Add(lblTo);
        flowFilter.Controls.Add(dtpTo);
        flowFilter.Dock = DockStyle.Fill;
        flowFilter.Location = new Point(0, 0);
        flowFilter.Name = "flowFilter";
        flowFilter.Padding = new Padding(8, 2, 8, 2);
        flowFilter.Size = new Size(880, 54);
        flowFilter.TabIndex = 0;
        flowFilter.WrapContents = false;
        // 
        // lblCustomerCaption
        // 
        lblCustomerCaption.AutoSize = true;
        lblCustomerCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCustomerCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblCustomerCaption.Location = new Point(781, 14);
        lblCustomerCaption.Margin = new Padding(4, 12, 2, 12);
        lblCustomerCaption.Name = "lblCustomerCaption";
        lblCustomerCaption.Size = new Size(79, 24);
        lblCustomerCaption.TabIndex = 0;
        lblCustomerCaption.Text = "العميل:";
        // 
        // lblSelectedCustomer
        // 
        lblSelectedCustomer.AutoEllipsis = true;
        lblSelectedCustomer.BackColor = System.Drawing.Color.White;
        lblSelectedCustomer.BorderStyle = BorderStyle.FixedSingle;
        lblSelectedCustomer.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblSelectedCustomer.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblSelectedCustomer.Location = new Point(617, 14);
        lblSelectedCustomer.Margin = new Padding(2, 12, 2, 12);
        lblSelectedCustomer.Name = "lblSelectedCustomer";
        lblSelectedCustomer.Size = new Size(160, 32);
        lblSelectedCustomer.TabIndex = 1;
        lblSelectedCustomer.Text = "— اختر عميلاً —";
        lblSelectedCustomer.TextAlign = ContentAlignment.MiddleCenter;
        tooltip.SetToolTip(lblSelectedCustomer, "العميل المختار لعرض كشف حسابه");
        // 
        // txtCustomerId
        // 
        txtCustomerId.BackColor = SystemColors.Control;
        txtCustomerId.BorderStyle = BorderStyle.FixedSingle;
        txtCustomerId.Enabled = false;
        txtCustomerId.Font = new Font("Tahoma", 10F);
        txtCustomerId.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtCustomerId.Location = new Point(555, 14);
        txtCustomerId.Margin = new Padding(2, 12, 2, 12);
        txtCustomerId.Name = "txtCustomerId";
        txtCustomerId.ReadOnly = true;
        txtCustomerId.Size = new Size(58, 32);
        txtCustomerId.TabIndex = 8;
        txtCustomerId.TabStop = false;
        txtCustomerId.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtCustomerId, "رقم العميل في قاعدة البيانات");
        // 
        // btnPickCustomer
        // 
        btnPickCustomer.AutoSize = true;
        btnPickCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickCustomer.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickCustomer.Cursor = Cursors.Hand;
        btnPickCustomer.FlatAppearance.BorderSize = 0;
        btnPickCustomer.FlatStyle = FlatStyle.Flat;
        btnPickCustomer.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickCustomer.ForeColor = System.Drawing.Color.White;
        btnPickCustomer.Location = new Point(366, 14);
        btnPickCustomer.Margin = new Padding(2, 12, 2, 12);
        btnPickCustomer.MaximumSize = new Size(0, 35);
        btnPickCustomer.MinimumSize = new Size(0, 35);
        btnPickCustomer.Name = "btnPickCustomer";
        btnPickCustomer.Padding = new Padding(12, 0, 12, 0);
        btnPickCustomer.Size = new Size(184, 35);
        btnPickCustomer.TabIndex = 7;
        btnPickCustomer.Text = "✅ اختيار عميل";
        tooltip.SetToolTip(btnPickCustomer, "اختيار العميل من قائمة العملاء بالبحث (F4)");
        btnPickCustomer.UseVisualStyleBackColor = false;
        btnPickCustomer.Click += btnPickCustomer_Click;
        // 
        // lblFrom
        // 
        lblFrom.AutoSize = true;
        lblFrom.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFrom.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblFrom.Location = new Point(314, 14);
        lblFrom.Margin = new Padding(4, 12, 2, 12);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(46, 24);
        lblFrom.TabIndex = 3;
        lblFrom.Text = "من:";
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = System.Drawing.Color.White;
        dtpFrom.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(190, 14);
        dtpFrom.Margin = new Padding(2, 12, 2, 12);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(120, 32);
        dtpFrom.TabIndex = 4;
        dtpFrom.ValueChanged += dtpFrom_ValueChanged;
        // 
        // lblTo
        // 
        lblTo.AutoSize = true;
        lblTo.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTo.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblTo.Location = new Point(132, 14);
        lblTo.Margin = new Padding(4, 12, 2, 12);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(52, 24);
        lblTo.TabIndex = 5;
        lblTo.Text = "إلى:";
        // 
        // dtpTo
        // 
        dtpTo.BackColor = System.Drawing.Color.White;
        dtpTo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(8, 14);
        dtpTo.Margin = new Padding(2, 12, 2, 12);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(120, 32);
        dtpTo.TabIndex = 6;
        dtpTo.ValueChanged += dtpTo_ValueChanged;
        // 
        // pnlStats
        // 
        pnlStats.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlStats.Controls.Add(flowCards);
        pnlStats.Dock = DockStyle.Top;
        pnlStats.Location = new Point(0, 193);
        pnlStats.Name = "pnlStats";
        pnlStats.Size = new Size(880, 100);
        pnlStats.TabIndex = 3;
        // 
        // flowCards
        // 
        flowCards.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flowCards.Controls.Add(cardOpening);
        flowCards.Controls.Add(cardDebit);
        flowCards.Controls.Add(cardCredit);
        flowCards.Controls.Add(cardClosing);
        flowCards.Dock = DockStyle.Fill;
        flowCards.Location = new Point(0, 0);
        flowCards.Name = "flowCards";
        flowCards.Padding = new Padding(8, 6, 8, 6);
        flowCards.Size = new Size(880, 100);
        flowCards.TabIndex = 0;
        // 
        // cardOpening
        // 
        cardOpening.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        cardOpening.Controls.Add(cardOpeningAccent);
        cardOpening.Controls.Add(cardOpeningTitle);
        cardOpening.Controls.Add(cardOpeningValue);
        cardOpening.Location = new Point(666, 12);
        cardOpening.Margin = new Padding(8, 6, 8, 6);
        cardOpening.Name = "cardOpening";
        cardOpening.Padding = new Padding(10, 4, 10, 4);
        cardOpening.Size = new Size(190, 72);
        cardOpening.TabIndex = 0;
        // 
        // cardOpeningAccent
        // 
        cardOpeningAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(149), Convert.ToInt32(165), Convert.ToInt32(166));
        cardOpeningAccent.Dock = DockStyle.Bottom;
        cardOpeningAccent.Location = new Point(10, 65);
        cardOpeningAccent.Name = "cardOpeningAccent";
        cardOpeningAccent.Size = new Size(170, 3);
        cardOpeningAccent.TabIndex = 0;
        // 
        // cardOpeningTitle
        // 
        cardOpeningTitle.AutoSize = true;
        cardOpeningTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardOpeningTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        cardOpeningTitle.Location = new Point(10, 4);
        cardOpeningTitle.Name = "cardOpeningTitle";
        cardOpeningTitle.Size = new Size(134, 22);
        cardOpeningTitle.TabIndex = 1;
        cardOpeningTitle.Text = "الرصيد السابق";
        // 
        // cardOpeningValue
        // 
        cardOpeningValue.AutoSize = true;
        cardOpeningValue.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardOpeningValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(52), Convert.ToInt32(73), Convert.ToInt32(94));
        cardOpeningValue.Location = new Point(10, 28);
        cardOpeningValue.Name = "cardOpeningValue";
        cardOpeningValue.Size = new Size(78, 34);
        cardOpeningValue.TabIndex = 2;
        cardOpeningValue.Text = "0.00";
        // 
        // cardDebit
        // 
        cardDebit.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        cardDebit.Controls.Add(cardDebitAccent);
        cardDebit.Controls.Add(cardDebitTitle);
        cardDebit.Controls.Add(cardDebitValue);
        cardDebit.Location = new Point(460, 12);
        cardDebit.Margin = new Padding(8, 6, 8, 6);
        cardDebit.Name = "cardDebit";
        cardDebit.Padding = new Padding(10, 4, 10, 4);
        cardDebit.Size = new Size(190, 72);
        cardDebit.TabIndex = 1;
        // 
        // cardDebitAccent
        // 
        cardDebitAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(192), Convert.ToInt32(57), Convert.ToInt32(43));
        cardDebitAccent.Dock = DockStyle.Bottom;
        cardDebitAccent.Location = new Point(10, 65);
        cardDebitAccent.Name = "cardDebitAccent";
        cardDebitAccent.Size = new Size(170, 3);
        cardDebitAccent.TabIndex = 0;
        // 
        // cardDebitTitle
        // 
        cardDebitTitle.AutoSize = true;
        cardDebitTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardDebitTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        cardDebitTitle.Location = new Point(10, 4);
        cardDebitTitle.Name = "cardDebitTitle";
        cardDebitTitle.Size = new Size(135, 22);
        cardDebitTitle.TabIndex = 1;
        cardDebitTitle.Text = "إجمالي المدين";
        // 
        // cardDebitValue
        // 
        cardDebitValue.AutoSize = true;
        cardDebitValue.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardDebitValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(192), Convert.ToInt32(57), Convert.ToInt32(43));
        cardDebitValue.Location = new Point(10, 28);
        cardDebitValue.Name = "cardDebitValue";
        cardDebitValue.Size = new Size(78, 34);
        cardDebitValue.TabIndex = 2;
        cardDebitValue.Text = "0.00";
        // 
        // cardCredit
        // 
        cardCredit.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        cardCredit.Controls.Add(cardCreditAccent);
        cardCredit.Controls.Add(cardCreditTitle);
        cardCredit.Controls.Add(cardCreditValue);
        cardCredit.Location = new Point(254, 12);
        cardCredit.Margin = new Padding(8, 6, 8, 6);
        cardCredit.Name = "cardCredit";
        cardCredit.Padding = new Padding(10, 4, 10, 4);
        cardCredit.Size = new Size(190, 72);
        cardCredit.TabIndex = 2;
        // 
        // cardCreditAccent
        // 
        cardCreditAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(39), Convert.ToInt32(174), Convert.ToInt32(96));
        cardCreditAccent.Dock = DockStyle.Bottom;
        cardCreditAccent.Location = new Point(10, 65);
        cardCreditAccent.Name = "cardCreditAccent";
        cardCreditAccent.Size = new Size(170, 3);
        cardCreditAccent.TabIndex = 0;
        // 
        // cardCreditTitle
        // 
        cardCreditTitle.AutoSize = true;
        cardCreditTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardCreditTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        cardCreditTitle.Location = new Point(10, 4);
        cardCreditTitle.Name = "cardCreditTitle";
        cardCreditTitle.Size = new Size(129, 22);
        cardCreditTitle.TabIndex = 1;
        cardCreditTitle.Text = "إجمالي الدائن";
        // 
        // cardCreditValue
        // 
        cardCreditValue.AutoSize = true;
        cardCreditValue.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardCreditValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(39), Convert.ToInt32(174), Convert.ToInt32(96));
        cardCreditValue.Location = new Point(10, 28);
        cardCreditValue.Name = "cardCreditValue";
        cardCreditValue.Size = new Size(78, 34);
        cardCreditValue.TabIndex = 2;
        cardCreditValue.Text = "0.00";
        // 
        // cardClosing
        // 
        cardClosing.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        cardClosing.Controls.Add(cardClosingAccent);
        cardClosing.Controls.Add(cardClosingTitle);
        cardClosing.Controls.Add(cardClosingValue);
        cardClosing.Location = new Point(48, 12);
        cardClosing.Margin = new Padding(8, 6, 8, 6);
        cardClosing.Name = "cardClosing";
        cardClosing.Padding = new Padding(10, 4, 10, 4);
        cardClosing.Size = new Size(190, 72);
        cardClosing.TabIndex = 3;
        // 
        // cardClosingAccent
        // 
        cardClosingAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(243), Convert.ToInt32(156), Convert.ToInt32(18));
        cardClosingAccent.Dock = DockStyle.Bottom;
        cardClosingAccent.Location = new Point(10, 65);
        cardClosingAccent.Name = "cardClosingAccent";
        cardClosingAccent.Size = new Size(170, 3);
        cardClosingAccent.TabIndex = 0;
        // 
        // cardClosingTitle
        // 
        cardClosingTitle.AutoSize = true;
        cardClosingTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardClosingTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        cardClosingTitle.Location = new Point(10, 4);
        cardClosingTitle.Name = "cardClosingTitle";
        cardClosingTitle.Size = new Size(132, 22);
        cardClosingTitle.TabIndex = 1;
        cardClosingTitle.Text = "الرصيد النهائي";
        // 
        // cardClosingValue
        // 
        cardClosingValue.AutoSize = true;
        cardClosingValue.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cardClosingValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(52), Convert.ToInt32(73), Convert.ToInt32(94));
        cardClosingValue.Location = new Point(10, 28);
        cardClosingValue.Name = "cardClosingValue";
        cardClosingValue.Size = new Size(78, 34);
        cardClosingValue.TabIndex = 2;
        cardClosingValue.Text = "0.00";
        // 
        // lblAgingTitle
        // 
        lblAgingTitle.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblAgingTitle.Dock = DockStyle.Top;
        lblAgingTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblAgingTitle.ForeColor = System.Drawing.Color.White;
        lblAgingTitle.Location = new Point(0, 0);
        lblAgingTitle.Name = "lblAgingTitle";
        lblAgingTitle.Size = new Size(880, 28);
        lblAgingTitle.TabIndex = 0;
        lblAgingTitle.Text = "تحليل أعمار الديون — حتى تاريخ اليوم";
        lblAgingTitle.TextAlign = ContentAlignment.MiddleCenter;
        tooltip.SetToolTip(lblAgingTitle, "تحليل أعمار الديون يُحسب حتى تاريخ اليوم (وليس حتى نهاية الفترة المحددة في الكشف)");
        // 
        // dgvAging
        // 
        dgvAging.AllowUserToAddRows = false;
        dgvAging.AllowUserToDeleteRows = false;
        dgvAging.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvAging.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvAging.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAging.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvAging.BorderStyle = BorderStyle.None;
        dgvAging.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvAging.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvAging.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvAging.ColumnHeadersHeight = 45;
        dgvAging.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvAging.DefaultCellStyle = dataGridViewCellStyle3;
        dgvAging.Dock = DockStyle.Fill;
        dgvAging.EnableHeadersVisualStyles = false;
        dgvAging.GridColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        dgvAging.Location = new Point(0, 28);
        dgvAging.MultiSelect = false;
        dgvAging.Name = "dgvAging";
        dgvAging.ReadOnly = true;
        dgvAging.RowHeadersVisible = false;
        dgvAging.RowHeadersWidth = 62;
        dgvAging.RowTemplate.Height = 28;
        dgvAging.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAging.Size = new Size(880, 92);
        dgvAging.TabIndex = 1;
        dgvAging.TabStop = false;
        dgvAging.CellFormatting += dgvAging_CellFormatting;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFooter.Controls.Add(lblRecordsLabel);
        pnlFooter.Controls.Add(lblRecordsCount);
        pnlFooter.Controls.Add(lblFooterLine);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 669);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(880, 54);
        pnlFooter.TabIndex = 5;
        // 
        // lblRecordsLabel
        // 
        lblRecordsLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblRecordsLabel.AutoSize = true;
        lblRecordsLabel.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRecordsLabel.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        lblRecordsLabel.Location = new Point(330, 15);
        lblRecordsLabel.Margin = new Padding(4, 0, 4, 0);
        lblRecordsLabel.Name = "lblRecordsLabel";
        lblRecordsLabel.Size = new Size(135, 24);
        lblRecordsLabel.TabIndex = 1;
        lblRecordsLabel.Text = "عدد الحركات:";
        // 
        // lblRecordsCount
        // 
        lblRecordsCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblRecordsCount.AutoSize = true;
        lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblRecordsCount.Location = new Point(500, 15);
        lblRecordsCount.Margin = new Padding(4, 0, 4, 0);
        lblRecordsCount.Name = "lblRecordsCount";
        lblRecordsCount.Size = new Size(23, 24);
        lblRecordsCount.TabIndex = 2;
        lblRecordsCount.Text = "0";
        // 
        // lblFooterLine
        // 
        lblFooterLine.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        lblFooterLine.Dock = DockStyle.Top;
        lblFooterLine.Location = new Point(0, 0);
        lblFooterLine.Name = "lblFooterLine";
        lblFooterLine.Size = new Size(880, 2);
        lblFooterLine.TabIndex = 0;
        // 
        // dgvStatement
        // 
        dgvStatement.AllowUserToAddRows = false;
        dgvStatement.AllowUserToDeleteRows = false;
        dgvStatement.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvStatement.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvStatement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStatement.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvStatement.BorderStyle = BorderStyle.None;
        dgvStatement.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvStatement.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle5.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
        dgvStatement.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvStatement.ColumnHeadersHeight = 45;
        dgvStatement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvStatement.ContextMenuStrip = cmsStatement;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle6.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvStatement.DefaultCellStyle = dataGridViewCellStyle6;
        dgvStatement.Dock = DockStyle.Fill;
        dgvStatement.EnableHeadersVisualStyles = false;
        dgvStatement.GridColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        dgvStatement.Location = new Point(0, 0);
        dgvStatement.MultiSelect = false;
        dgvStatement.Name = "dgvStatement";
        dgvStatement.ReadOnly = true;
        dgvStatement.RowHeadersVisible = false;
        dgvStatement.RowHeadersWidth = 62;
        dgvStatement.RowTemplate.Height = 32;
        dgvStatement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStatement.Size = new Size(880, 252);
        dgvStatement.TabIndex = 4;
        dgvStatement.TabStop = false;
        tooltip.SetToolTip(dgvStatement, "انقر مرتين لعرض تفاصيل الحركة");
        dgvStatement.CellFormatting += dgvStatement_CellFormatting;
        dgvStatement.DoubleClick += dgvStatement_DoubleClick;
        // 
        // cmsStatement
        // 
        cmsStatement.ImageScalingSize = new Size(24, 24);
        cmsStatement.Items.AddRange(new ToolStripItem[] { cmsStatementRefresh, cmsStatementClose });
        cmsStatement.Name = "cmsStatement";
        cmsStatement.Size = new Size(198, 68);
        // 
        // cmsStatementRefresh
        // 
        cmsStatementRefresh.Name = "cmsStatementRefresh";
        cmsStatementRefresh.Size = new Size(197, 32);
        cmsStatementRefresh.Text = "🔄 تحديث (F5)";
        cmsStatementRefresh.Click += cmsStatementRefresh_Click;
        // 
        // cmsStatementClose
        // 
        cmsStatementClose.Name = "cmsStatementClose";
        cmsStatementClose.Size = new Size(197, 32);
        cmsStatementClose.Text = "✖ إغلاق";
        cmsStatementClose.Click += cmsStatementClose_Click;
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 293);
        splitMain.Name = "splitMain";
        splitMain.Orientation = Orientation.Horizontal;
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.Controls.Add(lblNoData);
        splitMain.Panel1.Controls.Add(dgvStatement);
        splitMain.Panel1.RightToLeft = RightToLeft.Yes;
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(dgvAging);
        splitMain.Panel2.Controls.Add(lblAgingTitle);
        splitMain.Panel2.RightToLeft = RightToLeft.Yes;
        splitMain.Panel2MinSize = 120;
        splitMain.Size = new Size(880, 376);
        splitMain.SplitterDistance = 252;
        splitMain.TabIndex = 4;
        // 
        // lblNoData
        // 
        lblNoData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblNoData.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        lblNoData.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblNoData.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblNoData.Location = new Point(0, 0);
        lblNoData.Name = "lblNoData";
        lblNoData.Size = new Size(880, 252);
        lblNoData.TabIndex = 5;
        lblNoData.Text = "لا توجد حركات في الفترة المحددة";
        lblNoData.TextAlign = ContentAlignment.MiddleCenter;
        lblNoData.Visible = false;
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
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(880, 723);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(splitMain);
        pnlContent.Controls.Add(pnlFooter);
        pnlContent.Controls.Add(pnlStats);
        pnlContent.Controls.Add(pnlFilter);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlHeader);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(880, 723);
        pnlContent.TabIndex = 0;
        // 
        // frmCustomerStatement
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        CancelButton = btnClose;
        ClientSize = new Size(880, 723);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmCustomerStatement";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "كشف حساب عميل";
        Load += frmCustomerStatement_Load;
        pnlHeader.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFilter.ResumeLayout(false);
        flowFilter.ResumeLayout(false);
        flowFilter.PerformLayout();
        pnlStats.ResumeLayout(false);
        flowCards.ResumeLayout(false);
        cardOpening.ResumeLayout(false);
        cardOpening.PerformLayout();
        cardDebit.ResumeLayout(false);
        cardDebit.PerformLayout();
        cardCredit.ResumeLayout(false);
        cardCredit.PerformLayout();
        cardClosing.ResumeLayout(false);
        cardClosing.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAging).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStatement).EndInit();
        cmsStatement.ResumeLayout(false);
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblMode;
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private Panel pnlFilter;
    private FlowLayoutPanel flowFilter;
    private Label lblCustomerCaption;
    private Label lblSelectedCustomer;
    private TextBox txtCustomerId;
    private Button btnPickCustomer;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Button btnRefresh;
    private Panel pnlStats;
    private FlowLayoutPanel flowCards;
    private Panel cardOpening;
    private Label cardOpeningAccent;
    private Label cardOpeningTitle;
    private Label cardOpeningValue;
    private Panel cardDebit;
    private Label cardDebitAccent;
    private Label cardDebitTitle;
    private Label cardDebitValue;
    private Panel cardCredit;
    private Label cardCreditAccent;
    private Label cardCreditTitle;
    private Label cardCreditValue;
    private Panel cardClosing;
    private Label cardClosingAccent;
    private Label cardClosingTitle;
    private Label cardClosingValue;
    private SplitContainer splitMain;
    private Label lblAgingTitle;
    private DataGridView dgvAging;
    private DataGridView dgvStatement;
    private Panel pnlFooter;
    private Label lblFooterLine;
    private Button btnClose;
    private Label lblRecordsLabel;
    private Label lblRecordsCount;
    private Label lblNoData;
    private ToolTip tooltip;
    private ContextMenuStrip cmsStatement;
    private ToolStripMenuItem cmsStatementRefresh;
    private ToolStripMenuItem cmsStatementClose;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
