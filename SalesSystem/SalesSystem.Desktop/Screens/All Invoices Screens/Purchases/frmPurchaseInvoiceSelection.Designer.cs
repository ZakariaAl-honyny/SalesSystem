namespace SalesSystem.Desktop.Screens.Purchases.Forms
{
    partial class frmPurchaseInvoiceSelection
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            tooltip = new ToolTip(components);
            btnSelect = new Button();
            btnViewInvoice = new Button();
            btnCancel = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            cbStatus = new ComboBox();
            btnClearFilters = new Button();
            dgvInvoices = new DataGridView();
            colInvId = new DataGridViewTextBoxColumn();
            colInvNo = new DataGridViewTextBoxColumn();
            colInvDate = new DataGridViewTextBoxColumn();
            colInvSupplier = new DataGridViewTextBoxColumn();
            colInvPaymentType = new DataGridViewTextBoxColumn();
            colInvTotal = new DataGridViewTextBoxColumn();
            colInvPaid = new DataGridViewTextBoxColumn();
            colInvRemaining = new DataGridViewTextBoxColumn();
            colInvStatus = new DataGridViewTextBoxColumn();
            cmsRows = new ContextMenuStrip(components);
            cmsSelect = new ToolStripMenuItem();
            cmsSeparator = new ToolStripSeparator();
            cmsRefresh = new ToolStripMenuItem();
            dgvLines = new DataGridView();
            colLineId = new DataGridViewTextBoxColumn();
            colLineProductId = new DataGridViewTextBoxColumn();
            colLineProduct = new DataGridViewTextBoxColumn();
            colLineQuantity = new DataGridViewTextBoxColumn();
            colLineCost = new DataGridViewTextBoxColumn();
            colLineDiscount = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            pnlHeader = new Panel();
            lblMode = new Label();
            gbToolbar = new GroupBox();
            pnlToolbar = new Panel();
            flpToolbar = new FlowLayoutPanel();
            pnlFilters = new Panel();
            gbFilter = new GroupBox();
            lblSearch = new Label();
            lblStatus = new Label();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnToggleFilters = new Button();
            gbSummary = new GroupBox();
            pnlSummary = new Panel();
            flpSummary = new FlowLayoutPanel();
            lblRecordsCount = new Label();
            gbFooter = new GroupBox();
            pnlFooter = new Panel();
            lblHint = new Label();
            pnlGrid = new Panel();
            gbLines = new GroupBox();
            lblNoData = new Label();
            lblInvoiceSummary = new Label();
            gbInvoices = new GroupBox();
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            cmsRows.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
            pnlHeader.SuspendLayout();
            gbToolbar.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            pnlFilters.SuspendLayout();
            gbFilter.SuspendLayout();
            gbSummary.SuspendLayout();
            pnlSummary.SuspendLayout();
            flpSummary.SuspendLayout();
            gbFooter.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlGrid.SuspendLayout();
            gbLines.SuspendLayout();
            gbInvoices.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // btnSelect
            // 
            btnSelect.AutoSize = true;
            btnSelect.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSelect.BackColor = Color.FromArgb(25, 135, 84);
            btnSelect.Cursor = Cursors.Hand;
            btnSelect.Enabled = false;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnSelect.ForeColor = Color.White;
            btnSelect.Location = new Point(1046, 10);
            btnSelect.Margin = new Padding(4, 0, 4, 0);
            btnSelect.MaximumSize = new Size(0, 35);
            btnSelect.MinimumSize = new Size(0, 35);
            btnSelect.Name = "btnSelect";
            btnSelect.Padding = new Padding(12, 0, 12, 0);
            btnSelect.TabIndex = 0;
            btnSelect.Text = "✅ اختيار";
            tooltip.SetToolTip(btnSelect, "اختيار الفاتورة المحددة والرجوع بها إلى شاشة المرتجع (Enter)");
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnViewInvoice
            // 
            btnViewInvoice.AutoSize = true;
            btnViewInvoice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnViewInvoice.BackColor = Color.FromArgb(23, 162, 184);
            btnViewInvoice.Cursor = Cursors.Hand;
            btnViewInvoice.Enabled = false;
            btnViewInvoice.Visible = false;
            btnViewInvoice.FlatAppearance.BorderSize = 0;
            btnViewInvoice.FlatStyle = FlatStyle.Flat;
            btnViewInvoice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnViewInvoice.ForeColor = Color.White;
            btnViewInvoice.Location = new Point(870, 10);
            btnViewInvoice.Margin = new Padding(4, 0, 4, 0);
            btnViewInvoice.MaximumSize = new Size(0, 35);
            btnViewInvoice.MinimumSize = new Size(0, 35);
            btnViewInvoice.Name = "btnViewInvoice";
            btnViewInvoice.Padding = new Padding(12, 0, 12, 0);
            btnViewInvoice.TabIndex = 3;
            btnViewInvoice.Text = "👁️ عرض / تعديل الفاتورة";
            tooltip.SetToolTip(btnViewInvoice, "فتح شاشة الفاتورة المحددة — المُرحّلة تُفتح للعرض فقط والمسودة قابلة للتعديل");
            btnViewInvoice.UseVisualStyleBackColor = false;
            btnViewInvoice.Click += btnViewInvoice_Click;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(744, 10);
            btnCancel.Margin = new Padding(4, 0, 4, 0);
            btnCancel.MaximumSize = new Size(0, 35);
            btnCancel.MinimumSize = new Size(0, 35);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(12, 0, 12, 0);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "✖ إلغاء";
            tooltip.SetToolTip(btnCancel, "إلغاء و إغلاق النافذة (Esc)");
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(618, 10);
            btnRefresh.Margin = new Padding(4, 0, 4, 0);
            btnRefresh.MaximumSize = new Size(0, 35);
            btnRefresh.MinimumSize = new Size(0, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "🔄 تحديث";
            tooltip.SetToolTip(btnRefresh, "إعادة تحميل القائمة من أولها (F5)");
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(415, 30);
            txtSearch.Margin = new Padding(0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "ابحث برقم الفاتورة أو اسم المورد أو البيان...";
            txtSearch.Size = new Size(400, 32);
            txtSearch.TabIndex = 1;
            tooltip.SetToolTip(txtSearch, "بحث فوري برقم الفاتورة أو اسم المورد أو البيان أو الصنف — F5 لتحديث القائمة");
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cbStatus
            // 
            cbStatus.BackColor = Color.White;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FlatStyle = FlatStyle.Flat;
            cbStatus.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(145, 30);
            cbStatus.Margin = new Padding(0);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(190, 32);
            cbStatus.TabIndex = 3;
            tooltip.SetToolTip(cbStatus, "تصفية حسب حالة الفاتورة");
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // btnClearFilters
            // 
            btnClearFilters.AutoSize = true;
            btnClearFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClearFilters.BackColor = Color.FromArgb(108, 117, 125);
            btnClearFilters.Cursor = Cursors.Hand;
            btnClearFilters.Enabled = false;
            btnClearFilters.FlatAppearance.BorderSize = 0;
            btnClearFilters.FlatStyle = FlatStyle.Flat;
            btnClearFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClearFilters.ForeColor = Color.White;
            btnClearFilters.Location = new Point(145, 67);
            btnClearFilters.Margin = new Padding(0);
            btnClearFilters.MaximumSize = new Size(0, 35);
            btnClearFilters.MinimumSize = new Size(0, 35);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Padding = new Padding(12, 0, 12, 0);
            btnClearFilters.TabIndex = 8;
            btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
            tooltip.SetToolTip(btnClearFilters, "مسح التصفية فقط — لا يعيد تحميل بيانات الشاشة ولا يغيّر الفاتورة المحددة");
            btnClearFilters.UseVisualStyleBackColor = false;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // dgvInvoices
            // 
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.AllowUserToDeleteRows = false;
            dgvInvoices.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
            dgvInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoices.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvInvoices.BorderStyle = BorderStyle.None;
            dgvInvoices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoices.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInvoices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoices.ColumnHeadersHeight = 45;
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInvoices.Columns.AddRange(new DataGridViewColumn[] { colInvId, colInvNo, colInvDate, colInvSupplier, colInvPaymentType, colInvTotal, colInvPaid, colInvRemaining, colInvStatus });
            dgvInvoices.ContextMenuStrip = cmsRows;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Tahoma", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvInvoices.DefaultCellStyle = dataGridViewCellStyle4;
            dgvInvoices.Dock = DockStyle.Fill;
            dgvInvoices.EnableHeadersVisualStyles = false;
            dgvInvoices.GridColor = Color.FromArgb(205, 225, 205);
            dgvInvoices.Location = new Point(6, 29);
            dgvInvoices.Margin = new Padding(0);
            dgvInvoices.MultiSelect = false;
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.ReadOnly = true;
            dgvInvoices.RowHeadersVisible = false;
            dgvInvoices.RowHeadersWidth = 62;
            dgvInvoices.RowTemplate.Height = 32;
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.Size = new Size(1188, 175);
            dgvInvoices.TabIndex = 0;
            tooltip.SetToolTip(dgvInvoices, "قائمة فواتير الشراء — انقر مرتين (أو Enter) للاختيار");
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;
            dgvInvoices.DoubleClick += dgvInvoices_DoubleClick;
            // 
            // colInvId
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colInvId.DefaultCellStyle = dataGridViewCellStyle3;
            colInvId.FillWeight = 5F;
            colInvId.HeaderText = "الرقم";
            colInvId.MinimumWidth = 55;
            colInvId.Name = "colInvId";
            colInvId.ReadOnly = true;
            colInvId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvNo
            // 
            colInvNo.FillWeight = 10F;
            colInvNo.HeaderText = "رقم الفاتورة";
            colInvNo.MinimumWidth = 80;
            colInvNo.Name = "colInvNo";
            colInvNo.ReadOnly = true;
            colInvNo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvDate
            // 
            colInvDate.FillWeight = 11F;
            colInvDate.HeaderText = "التاريخ";
            colInvDate.MinimumWidth = 90;
            colInvDate.Name = "colInvDate";
            colInvDate.ReadOnly = true;
            colInvDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvSupplier
            // 
            colInvSupplier.FillWeight = 24F;
            colInvSupplier.HeaderText = "المورد";
            colInvSupplier.MinimumWidth = 140;
            colInvSupplier.Name = "colInvSupplier";
            colInvSupplier.ReadOnly = true;
            colInvSupplier.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvPaymentType
            // 
            colInvPaymentType.FillWeight = 10F;
            colInvPaymentType.HeaderText = "نوع الدفع";
            colInvPaymentType.MinimumWidth = 80;
            colInvPaymentType.Name = "colInvPaymentType";
            colInvPaymentType.ReadOnly = true;
            colInvPaymentType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvTotal
            // 
            colInvTotal.FillWeight = 11F;
            colInvTotal.HeaderText = "الإجمالي";
            colInvTotal.MinimumWidth = 100;
            colInvTotal.Name = "colInvTotal";
            colInvTotal.ReadOnly = true;
            colInvTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvPaid
            // 
            colInvPaid.FillWeight = 11F;
            colInvPaid.HeaderText = "المدفوع";
            colInvPaid.MinimumWidth = 100;
            colInvPaid.Name = "colInvPaid";
            colInvPaid.ReadOnly = true;
            colInvPaid.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvRemaining
            // 
            colInvRemaining.FillWeight = 11F;
            colInvRemaining.HeaderText = "المتبقي";
            colInvRemaining.MinimumWidth = 100;
            colInvRemaining.Name = "colInvRemaining";
            colInvRemaining.ReadOnly = true;
            colInvRemaining.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInvStatus
            // 
            colInvStatus.FillWeight = 10F;
            colInvStatus.HeaderText = "الحالة";
            colInvStatus.MinimumWidth = 80;
            colInvStatus.Name = "colInvStatus";
            colInvStatus.ReadOnly = true;
            colInvStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // cmsRows
            // 
            cmsRows.ImageScalingSize = new Size(24, 24);
            cmsRows.Items.AddRange(new ToolStripItem[] { cmsSelect, cmsSeparator, cmsRefresh });
            cmsRows.Name = "cmsRows";
            cmsRows.RightToLeft = RightToLeft.Yes;
            cmsRows.Size = new Size(198, 74);
            cmsRows.Opening += cmsRows_Opening;
            // 
            // cmsSelect
            // 
            cmsSelect.Name = "cmsSelect";
            cmsSelect.Size = new Size(197, 32);
            cmsSelect.Text = "✔ اختيار";
            cmsSelect.Click += cmsSelect_Click;
            // 
            // cmsSeparator
            // 
            cmsSeparator.Name = "cmsSeparator";
            cmsSeparator.Size = new Size(194, 6);
            // 
            // cmsRefresh
            // 
            cmsRefresh.Name = "cmsRefresh";
            cmsRefresh.Size = new Size(197, 32);
            cmsRefresh.Text = "🔄 تحديث (F5)";
            cmsRefresh.Click += cmsRefresh_Click;
            // 
            // dgvLines
            // 
            dgvLines.AllowUserToAddRows = false;
            dgvLines.AllowUserToDeleteRows = false;
            dgvLines.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(245, 252, 245);
            dgvLines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLines.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvLines.BorderStyle = BorderStyle.None;
            dgvLines.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLines.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvLines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvLines.ColumnHeadersHeight = 45;
            dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLines.Columns.AddRange(new DataGridViewColumn[] { colLineId, colLineProductId, colLineProduct, colLineQuantity, colLineCost, colLineDiscount, colLineTotal });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Tahoma", 10F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvLines.DefaultCellStyle = dataGridViewCellStyle9;
            dgvLines.Dock = DockStyle.Fill;
            dgvLines.EnableHeadersVisualStyles = false;
            dgvLines.GridColor = Color.FromArgb(205, 225, 205);
            dgvLines.Location = new Point(6, 29);
            dgvLines.Margin = new Padding(0);
            dgvLines.MultiSelect = false;
            dgvLines.Name = "dgvLines";
            dgvLines.ReadOnly = true;
            dgvLines.RowHeadersVisible = false;
            dgvLines.RowHeadersWidth = 62;
            dgvLines.RowTemplate.Height = 32;
            dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLines.Size = new Size(1188, 176);
            dgvLines.TabIndex = 2;
            tooltip.SetToolTip(dgvLines, "سطور الفاتورة المحددة");
            // 
            // colLineId
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLineId.DefaultCellStyle = dataGridViewCellStyle7;
            colLineId.FillWeight = 5F;
            colLineId.HeaderText = "رقم السطر";
            colLineId.MinimumWidth = 55;
            colLineId.Name = "colLineId";
            colLineId.ReadOnly = true;
            colLineId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLineProductId
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLineProductId.DefaultCellStyle = dataGridViewCellStyle8;
            colLineProductId.FillWeight = 6F;
            colLineProductId.HeaderText = "رقم الصنف";
            colLineProductId.MinimumWidth = 65;
            colLineProductId.Name = "colLineProductId";
            colLineProductId.ReadOnly = true;
            colLineProductId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLineProduct
            // 
            colLineProduct.FillWeight = 46F;
            colLineProduct.HeaderText = "الصنف";
            colLineProduct.MinimumWidth = 140;
            colLineProduct.Name = "colLineProduct";
            colLineProduct.ReadOnly = true;
            // 
            // colLineQuantity
            // 
            colLineQuantity.FillWeight = 12F;
            colLineQuantity.HeaderText = "الكمية";
            colLineQuantity.MinimumWidth = 80;
            colLineQuantity.Name = "colLineQuantity";
            colLineQuantity.ReadOnly = true;
            colLineQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLineCost
            // 
            colLineCost.FillWeight = 14F;
            colLineCost.HeaderText = "سعر التكلفة";
            colLineCost.MinimumWidth = 100;
            colLineCost.Name = "colLineCost";
            colLineCost.ReadOnly = true;
            colLineCost.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLineDiscount
            // 
            colLineDiscount.FillWeight = 14F;
            colLineDiscount.HeaderText = "الخصم";
            colLineDiscount.MinimumWidth = 90;
            colLineDiscount.Name = "colLineDiscount";
            colLineDiscount.ReadOnly = true;
            colLineDiscount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLineTotal
            // 
            colLineTotal.FillWeight = 14F;
            colLineTotal.HeaderText = "الإجمالي";
            colLineTotal.MinimumWidth = 100;
            colLineTotal.Name = "colLineTotal";
            colLineTotal.ReadOnly = true;
            colLineTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
            pnlHeader.Controls.Add(lblMode);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Fill;
            lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Margin = new Padding(0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1200, 56);
            lblMode.TabIndex = 0;
            lblMode.Text = "اختيار فاتورة شراء";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(pnlToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 56);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(6, 4, 6, 4);
            gbToolbar.Size = new Size(1200, 86);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الشاشة";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(170, 220, 170);
            pnlToolbar.Controls.Add(flpToolbar);
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Location = new Point(6, 29);
            pnlToolbar.Margin = new Padding(0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1188, 53);
            pnlToolbar.TabIndex = 0;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(btnSelect);
            flpToolbar.Controls.Add(btnViewInvoice);
            flpToolbar.Controls.Add(btnCancel);
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.Location = new Point(0, 0);
            flpToolbar.Margin = new Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(10);
            flpToolbar.Size = new Size(1188, 53);
            flpToolbar.TabIndex = 0;
            flpToolbar.WrapContents = false;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
            pnlFilters.Controls.Add(gbFilter);
            pnlFilters.Controls.Add(btnToggleFilters);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(0, 142);
            pnlFilters.Margin = new Padding(0);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(6, 4, 6, 4);
            pnlFilters.Size = new Size(1200, 110);
            pnlFilters.TabIndex = 2;
            // 
            // gbFilter
            // 
            gbFilter.BackColor = Color.FromArgb(170, 220, 170);
            gbFilter.Controls.Add(lblSearch);
            gbFilter.Controls.Add(txtSearch);
            gbFilter.Controls.Add(lblStatus);
            gbFilter.Controls.Add(cbStatus);
            gbFilter.Controls.Add(lblFrom);
            gbFilter.Controls.Add(dtpFrom);
            gbFilter.Controls.Add(lblTo);
            gbFilter.Controls.Add(dtpTo);
            gbFilter.Controls.Add(btnClearFilters);
            gbFilter.Dock = DockStyle.Fill;
            gbFilter.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbFilter.Location = new Point(146, 4);
            gbFilter.Margin = new Padding(0);
            gbFilter.Name = "gbFilter";
            gbFilter.Padding = new Padding(10);
            gbFilter.RightToLeft = RightToLeft.Yes;
            gbFilter.Size = new Size(1048, 102);
            gbFilter.TabIndex = 0;
            gbFilter.TabStop = false;
            gbFilter.Text = "بحث وتصفية";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(33, 37, 41);
            lblSearch.Location = new Point(835, 34);
            lblSearch.Margin = new Padding(0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(60, 24);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "بحث:";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(33, 37, 41);
            lblStatus.Location = new Point(335, 34);
            lblStatus.Margin = new Padding(0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(72, 24);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "الحالة:";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblFrom.ForeColor = Color.FromArgb(33, 37, 41);
            lblFrom.Location = new Point(835, 70);
            lblFrom.Margin = new Padding(0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(46, 24);
            lblFrom.TabIndex = 4;
            lblFrom.Text = "من:";
            lblFrom.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpFrom
            // 
            dtpFrom.BackColor = Color.White;
            dtpFrom.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(665, 66);
            dtpFrom.Margin = new Padding(0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(154, 32);
            dtpFrom.TabIndex = 5;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblTo.ForeColor = Color.FromArgb(33, 37, 41);
            lblTo.Location = new Point(605, 70);
            lblTo.Margin = new Padding(0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(52, 24);
            lblTo.TabIndex = 6;
            lblTo.Text = "إلى:";
            lblTo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpTo
            // 
            dtpTo.BackColor = Color.White;
            dtpTo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(443, 66);
            dtpTo.Margin = new Padding(0);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(154, 32);
            dtpTo.TabIndex = 7;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // btnToggleFilters
            // 
            btnToggleFilters.BackColor = Color.FromArgb(248, 249, 250);
            btnToggleFilters.Cursor = Cursors.Hand;
            btnToggleFilters.Dock = DockStyle.Left;
            btnToggleFilters.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
            btnToggleFilters.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
            btnToggleFilters.FlatStyle = FlatStyle.Flat;
            btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnToggleFilters.ForeColor = Color.FromArgb(30, 41, 59);
            btnToggleFilters.Location = new Point(6, 4);
            btnToggleFilters.Name = "btnToggleFilters";
            btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
            btnToggleFilters.Size = new Size(140, 102);
            btnToggleFilters.TabIndex = 1;
            btnToggleFilters.Text = "🔽 إخفاء التصفية";
            btnToggleFilters.UseVisualStyleBackColor = false;
            // 
            // gbSummary
            // 
            gbSummary.BackColor = Color.FromArgb(170, 220, 170);
            gbSummary.Controls.Add(pnlSummary);
            gbSummary.Dock = DockStyle.Bottom;
            gbSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSummary.ForeColor = Color.FromArgb(33, 37, 41);
            gbSummary.Location = new Point(0, 731);
            gbSummary.Name = "gbSummary";
            gbSummary.Padding = new Padding(6, 4, 6, 4);
            gbSummary.Size = new Size(1200, 68);
            gbSummary.TabIndex = 3;
            gbSummary.TabStop = false;
            gbSummary.Text = "ملخص النتائج";
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
            pnlSummary.Controls.Add(flpSummary);
            pnlSummary.Dock = DockStyle.Fill;
            pnlSummary.Location = new Point(6, 29);
            pnlSummary.Margin = new Padding(0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(1188, 35);
            pnlSummary.TabIndex = 3;
            // 
            // flpSummary
            // 
            flpSummary.BackColor = Color.FromArgb(170, 220, 170);
            flpSummary.Controls.Add(lblRecordsCount);
            flpSummary.Dock = DockStyle.Fill;
            flpSummary.Location = new Point(0, 0);
            flpSummary.Margin = new Padding(0);
            flpSummary.Name = "flpSummary";
            flpSummary.Padding = new Padding(10, 8, 10, 8);
            flpSummary.Size = new Size(1188, 35);
            flpSummary.TabIndex = 0;
            flpSummary.WrapContents = false;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblRecordsCount.ForeColor = Color.FromArgb(14, 82, 52);
            lblRecordsCount.Location = new Point(1069, 8);
            lblRecordsCount.Margin = new Padding(4, 0, 24, 0);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(95, 24);
            lblRecordsCount.TabIndex = 0;
            lblRecordsCount.Text = "النتائج: 0";
            // 
            // gbFooter
            // 
            gbFooter.BackColor = Color.FromArgb(170, 220, 170);
            gbFooter.Controls.Add(pnlFooter);
            gbFooter.Dock = DockStyle.Bottom;
            gbFooter.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbFooter.ForeColor = Color.FromArgb(33, 37, 41);
            gbFooter.Location = new Point(0, 799);
            gbFooter.Name = "gbFooter";
            gbFooter.Padding = new Padding(6, 4, 6, 4);
            gbFooter.Size = new Size(1200, 61);
            gbFooter.TabIndex = 5;
            gbFooter.TabStop = false;
            gbFooter.Text = "تلميحات الاستخدام";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(170, 220, 170);
            pnlFooter.Controls.Add(lblHint);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(6, 29);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(10, 0, 10, 0);
            pnlFooter.Size = new Size(1188, 28);
            pnlFooter.TabIndex = 5;
            // 
            // lblHint
            // 
            lblHint.Dock = DockStyle.Fill;
            lblHint.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.FromArgb(33, 37, 41);
            lblHint.Location = new Point(10, 0);
            lblHint.Margin = new Padding(0);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(1168, 28);
            lblHint.TabIndex = 0;
            lblHint.Text = "↓ انتقال إلى القائمة · Enter اختيار · F5 تحديث · Esc إلغاء";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
            pnlGrid.Controls.Add(gbLines);
            pnlGrid.Controls.Add(lblNoData);
            pnlGrid.Controls.Add(lblInvoiceSummary);
            pnlGrid.Controls.Add(gbInvoices);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(0, 252);
            pnlGrid.Margin = new Padding(0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(0, 10, 0, 0);
            pnlGrid.Size = new Size(1200, 479);
            pnlGrid.TabIndex = 4;
            // 
            // gbLines
            // 
            gbLines.BackColor = Color.FromArgb(170, 220, 170);
            gbLines.Controls.Add(dgvLines);
            gbLines.Dock = DockStyle.Fill;
            gbLines.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbLines.ForeColor = Color.FromArgb(33, 37, 41);
            gbLines.Location = new Point(0, 246);
            gbLines.Name = "gbLines";
            gbLines.Padding = new Padding(6, 4, 6, 4);
            gbLines.Size = new Size(1200, 209);
            gbLines.TabIndex = 2;
            gbLines.TabStop = false;
            gbLines.Text = "سطور الفاتورة";
            // 
            // lblNoData
            // 
            lblNoData.BackColor = Color.FromArgb(245, 252, 245);
            lblNoData.Dock = DockStyle.Bottom;
            lblNoData.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblNoData.ForeColor = Color.FromArgb(14, 82, 52);
            lblNoData.Location = new Point(0, 455);
            lblNoData.Name = "lblNoData";
            lblNoData.Size = new Size(1200, 24);
            lblNoData.TabIndex = 3;
            lblNoData.Text = "لا توجد فواتير مطابقة للمعايير الحالية";
            lblNoData.TextAlign = ContentAlignment.MiddleCenter;
            lblNoData.Visible = false;
            // 
            // lblInvoiceSummary
            // 
            lblInvoiceSummary.AutoEllipsis = true;
            lblInvoiceSummary.Dock = DockStyle.Top;
            lblInvoiceSummary.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblInvoiceSummary.ForeColor = Color.FromArgb(14, 82, 52);
            lblInvoiceSummary.Location = new Point(0, 218);
            lblInvoiceSummary.Margin = new Padding(0);
            lblInvoiceSummary.Name = "lblInvoiceSummary";
            lblInvoiceSummary.Size = new Size(1200, 28);
            lblInvoiceSummary.TabIndex = 1;
            lblInvoiceSummary.Text = "لم تُحدَّد فاتورة";
            lblInvoiceSummary.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbInvoices
            // 
            gbInvoices.BackColor = Color.FromArgb(170, 220, 170);
            gbInvoices.Controls.Add(dgvInvoices);
            gbInvoices.Dock = DockStyle.Top;
            gbInvoices.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInvoices.ForeColor = Color.FromArgb(33, 37, 41);
            gbInvoices.Location = new Point(0, 10);
            gbInvoices.Name = "gbInvoices";
            gbInvoices.Padding = new Padding(6, 4, 6, 4);
            gbInvoices.Size = new Size(1200, 208);
            gbInvoices.TabIndex = 0;
            gbInvoices.TabStop = false;
            gbInvoices.Text = "فواتير الشراء";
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
            tlpRoot.Size = new Size(1200, 860);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(gbSummary);
            pnlContent.Controls.Add(gbFooter);
            pnlContent.Controls.Add(pnlFilters);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1200, 860);
            pnlContent.TabIndex = 0;
            // 
            // frmPurchaseInvoiceSelection
            // 
            AcceptButton = btnSelect;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            CancelButton = btnCancel;
            ClientSize = new Size(1200, 860);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = true;
            MinimumSize = new Size(1000, 700);
            MinimizeBox = true;
            Name = "frmPurchaseInvoiceSelection";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "اختيار فاتورة شراء";
            Load += frmPurchaseInvoiceSelection_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            cmsRows.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
            pnlHeader.ResumeLayout(false);
            gbToolbar.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            gbSummary.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            flpSummary.ResumeLayout(false);
            flpSummary.PerformLayout();
            gbFooter.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            gbLines.ResumeLayout(false);
            gbInvoices.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.ToolTip tooltip;
        private System.Windows.Forms.ContextMenuStrip cmsRows;
        private System.Windows.Forms.ToolStripMenuItem cmsSelect;
        private System.Windows.Forms.ToolStripSeparator cmsSeparator;
        private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnViewInvoice;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnToggleFilters;
        private System.Windows.Forms.GroupBox gbSummary;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.FlowLayoutPanel flpSummary;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.GroupBox gbFooter;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.GroupBox gbInvoices;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvPaymentType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvRemaining;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvStatus;
        private System.Windows.Forms.Label lblInvoiceSummary;
        private System.Windows.Forms.GroupBox gbLines;
        private System.Windows.Forms.DataGridView dgvLines;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
        private System.Windows.Forms.Label lblNoData;
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
    }
}
