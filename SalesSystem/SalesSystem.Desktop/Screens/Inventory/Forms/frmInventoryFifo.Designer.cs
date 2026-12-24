namespace SalesSystem.Desktop.Screens.Inventory.Forms;

partial class frmInventoryFifo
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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        tooltip = new ToolTip(components);
        dgvLayers = new DataGridView();
        cmsLayers = new ContextMenuStrip(components);
        miClose = new ToolStripMenuItem();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnClose = new Button();
        pnlTitle = new Panel();
        lblMode = new Label();
        pnlInfo = new Panel();
        gbInfo = new GroupBox();
        tlpInfo = new TableLayoutPanel();
        lblProduct = new Label();
        lblWarehouse = new Label();
        lblMethodBadge = new Label();
        gbGrid = new GroupBox();
        lblEmptyState = new Label();
        pnlFooter = new Panel();
        gbTotals = new GroupBox();
        tlpFooter = new TableLayoutPanel();
        lblTotalQtyCaption = new Label();
        lblTotalQtyValue = new Label();
        lblTotalCostCaption = new Label();
        lblTotalCostValue = new Label();
        lblNote = new Label();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        ((System.ComponentModel.ISupportInitialize)dgvLayers).BeginInit();
        cmsLayers.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlTitle.SuspendLayout();
        pnlInfo.SuspendLayout();
        gbInfo.SuspendLayout();
        tlpInfo.SuspendLayout();
        gbGrid.SuspendLayout();
        pnlFooter.SuspendLayout();
        gbTotals.SuspendLayout();
        tlpFooter.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // tooltip
        // 
        tooltip.AutoPopDelay = 6000;
        tooltip.InitialDelay = 300;
        tooltip.ReshowDelay = 100;
        // 
        // dgvLayers
        // 
        dgvLayers.AllowUserToAddRows = false;
        dgvLayers.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvLayers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvLayers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLayers.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvLayers.BorderStyle = BorderStyle.None;
        dgvLayers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvLayers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvLayers.ColumnHeadersHeight = 46;
        dgvLayers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvLayers.ContextMenuStrip = cmsLayers;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvLayers.DefaultCellStyle = dataGridViewCellStyle3;
        dgvLayers.Dock = DockStyle.Fill;
        dgvLayers.EnableHeadersVisualStyles = false;
        dgvLayers.GridColor = Color.FromArgb(205, 225, 205);
        dgvLayers.Location = new Point(8, 33);
        dgvLayers.MultiSelect = false;
        dgvLayers.Name = "dgvLayers";
        dgvLayers.ReadOnly = true;
        dgvLayers.RowHeadersVisible = false;
        dgvLayers.RowHeadersWidth = 62;
        dgvLayers.RowTemplate.Height = 30;
        dgvLayers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLayers.Size = new Size(1157, 323);
        dgvLayers.TabIndex = 0;
        tooltip.SetToolTip(dgvLayers, "الطبقة الأولى هي التالية للصرف");
        dgvLayers.CellFormatting += dgvLayers_CellFormatting;
        dgvLayers.RowPrePaint += dgvLayers_RowPrePaint;
        // 
        // cmsLayers
        // 
        cmsLayers.Font = new Font("Tahoma", 10F);
        cmsLayers.ImageScalingSize = new Size(24, 24);
        cmsLayers.Items.AddRange(new ToolStripItem[] { miClose });
        cmsLayers.Name = "cmsLayers";
        cmsLayers.RightToLeft = RightToLeft.Yes;
        cmsLayers.Size = new Size(237, 64);
        // 
        // miClose
        // 
        miClose.Name = "miClose";
        miClose.Size = new Size(236, 30);
        miClose.Text = "✖ إغلاق";
        miClose.Click += miClose_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.Cursor = Cursors.Hand;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(936, 6);
        btnClose.Margin = new Padding(6, 6, 0, 0);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.TabIndex = 4;
        btnClose.Text = "✖ إغلاق";
        tooltip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlTitle
        // 
        pnlTitle.BackColor = Color.FromArgb(170, 220, 170);
        pnlTitle.Controls.Add(lblMode);
        pnlTitle.Dock = DockStyle.Top;
        pnlTitle.Location = new Point(0, 0);
        pnlTitle.Name = "pnlTitle";
        pnlTitle.Size = new Size(1173, 52);
        pnlTitle.TabIndex = 0;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1173, 52);
        lblMode.TabIndex = 0;
        lblMode.Text = "طبقات الصرف FIFO / FEFO";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 52);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1173, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1161, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // pnlInfo
        // 
        pnlInfo.BackColor = Color.FromArgb(170, 220, 170);
        pnlInfo.Controls.Add(gbInfo);
        pnlInfo.Dock = DockStyle.Top;
        pnlInfo.Location = new Point(0, 135);
        pnlInfo.Name = "pnlInfo";
        pnlInfo.Padding = new Padding(8);
        pnlInfo.Size = new Size(1173, 84);
        pnlInfo.TabIndex = 2;
        // 
        // gbInfo
        // 
        gbInfo.BackColor = Color.FromArgb(170, 220, 170);
        gbInfo.Controls.Add(tlpInfo);
        gbInfo.Dock = DockStyle.Fill;
        gbInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbInfo.ForeColor = Color.FromArgb(33, 37, 41);
        gbInfo.Location = new Point(8, 8);
        gbInfo.Name = "gbInfo";
        gbInfo.Padding = new Padding(6);
        gbInfo.RightToLeft = RightToLeft.Yes;
        gbInfo.Size = new Size(1157, 68);
        gbInfo.TabIndex = 0;
        gbInfo.TabStop = false;
        gbInfo.Text = "بيانات الصنف";
        // 
        // tlpInfo
        // 
        tlpInfo.BackColor = Color.FromArgb(170, 220, 170);
        tlpInfo.ColumnCount = 3;
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tlpInfo.Controls.Add(lblProduct, 0, 0);
        tlpInfo.Controls.Add(lblWarehouse, 1, 0);
        tlpInfo.Controls.Add(lblMethodBadge, 2, 0);
        tlpInfo.Dock = DockStyle.Fill;
        tlpInfo.Location = new Point(6, 31);
        tlpInfo.Name = "tlpInfo";
        tlpInfo.RowCount = 1;
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpInfo.Size = new Size(1145, 31);
        tlpInfo.TabIndex = 0;
        // 
        // lblProduct
        // 
        lblProduct.Dock = DockStyle.Fill;
        lblProduct.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblProduct.ForeColor = Color.FromArgb(33, 37, 41);
        lblProduct.Location = new Point(757, 0);
        lblProduct.Margin = new Padding(3, 0, 12, 0);
        lblProduct.Name = "lblProduct";
        lblProduct.Size = new Size(385, 31);
        lblProduct.TabIndex = 0;
        lblProduct.Text = "الصنف: زيت نباتي 1 لتر";
        lblProduct.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblWarehouse
        // 
        lblWarehouse.Dock = DockStyle.Fill;
        lblWarehouse.Font = new Font("Tahoma", 10F);
        lblWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
        lblWarehouse.Location = new Point(357, 0);
        lblWarehouse.Margin = new Padding(3, 0, 12, 0);
        lblWarehouse.Name = "lblWarehouse";
        lblWarehouse.Size = new Size(385, 31);
        lblWarehouse.TabIndex = 1;
        lblWarehouse.Text = "المستودع: المستودع الرئيسي";
        lblWarehouse.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblMethodBadge
        // 
        lblMethodBadge.BackColor = Color.FromArgb(14, 165, 103);
        lblMethodBadge.Dock = DockStyle.Fill;
        lblMethodBadge.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblMethodBadge.ForeColor = Color.White;
        lblMethodBadge.Location = new Point(0, 4);
        lblMethodBadge.Margin = new Padding(12, 4, 0, 4);
        lblMethodBadge.Name = "lblMethodBadge";
        lblMethodBadge.Padding = new Padding(8, 2, 8, 2);
        lblMethodBadge.Size = new Size(333, 23);
        lblMethodBadge.TabIndex = 2;
        lblMethodBadge.Text = "FIFO / FEFO";
        lblMethodBadge.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbGrid
        // 
        gbGrid.BackColor = Color.FromArgb(170, 220, 170);
        gbGrid.Controls.Add(dgvLayers);
        gbGrid.Controls.Add(lblEmptyState);
        gbGrid.Dock = DockStyle.Fill;
        gbGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbGrid.ForeColor = Color.FromArgb(33, 37, 41);
        gbGrid.Location = new Point(0, 219);
        gbGrid.Name = "gbGrid";
        gbGrid.Padding = new Padding(8);
        gbGrid.RightToLeft = RightToLeft.Yes;
        gbGrid.Size = new Size(1173, 364);
        gbGrid.TabIndex = 3;
        gbGrid.TabStop = false;
        gbGrid.Text = "طبقات المخزون مرتبة بأولوية الصرف";
        // 
        // lblEmptyState
        // 
        lblEmptyState.BackColor = Color.FromArgb(220, 240, 220);
        lblEmptyState.Dock = DockStyle.Fill;
        lblEmptyState.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblEmptyState.ForeColor = Color.FromArgb(14, 82, 52);
        lblEmptyState.Location = new Point(8, 33);
        lblEmptyState.Name = "lblEmptyState";
        lblEmptyState.Size = new Size(1157, 323);
        lblEmptyState.TabIndex = 1;
        lblEmptyState.Text = "لا توجد بيانات";
        lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyState.Visible = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(170, 220, 170);
        pnlFooter.Controls.Add(gbTotals);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 583);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(8);
        pnlFooter.Size = new Size(1173, 120);
        pnlFooter.TabIndex = 4;
        // 
        // gbTotals
        // 
        gbTotals.BackColor = Color.FromArgb(170, 220, 170);
        gbTotals.Controls.Add(tlpFooter);
        gbTotals.Dock = DockStyle.Fill;
        gbTotals.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbTotals.ForeColor = Color.FromArgb(33, 37, 41);
        gbTotals.Location = new Point(8, 8);
        gbTotals.Name = "gbTotals";
        gbTotals.Padding = new Padding(6);
        gbTotals.RightToLeft = RightToLeft.Yes;
        gbTotals.Size = new Size(1157, 104);
        gbTotals.TabIndex = 0;
        gbTotals.TabStop = false;
        gbTotals.Text = "الإجماليات";
        // 
        // tlpFooter
        // 
        tlpFooter.BackColor = Color.FromArgb(170, 220, 170);
        tlpFooter.ColumnCount = 4;
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpFooter.Controls.Add(lblTotalQtyCaption, 0, 0);
        tlpFooter.Controls.Add(lblTotalQtyValue, 1, 0);
        tlpFooter.Controls.Add(lblTotalCostCaption, 2, 0);
        tlpFooter.Controls.Add(lblTotalCostValue, 3, 0);
        tlpFooter.Controls.Add(lblNote, 0, 1);
        tlpFooter.Dock = DockStyle.Fill;
        tlpFooter.Location = new Point(6, 31);
        tlpFooter.Name = "tlpFooter";
        tlpFooter.RowCount = 2;
        tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        tlpFooter.Size = new Size(1145, 67);
        tlpFooter.TabIndex = 0;
        // 
        // lblTotalQtyCaption
        // 
        lblTotalQtyCaption.Dock = DockStyle.Fill;
        lblTotalQtyCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblTotalQtyCaption.ForeColor = Color.FromArgb(14, 82, 52);
        lblTotalQtyCaption.Location = new Point(867, 0);
        lblTotalQtyCaption.Margin = new Padding(3, 0, 8, 0);
        lblTotalQtyCaption.Name = "lblTotalQtyCaption";
        lblTotalQtyCaption.Size = new Size(275, 38);
        lblTotalQtyCaption.TabIndex = 0;
        lblTotalQtyCaption.Text = "إجمالي الكمية المتبقية:";
        lblTotalQtyCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTotalQtyValue
        // 
        lblTotalQtyValue.Dock = DockStyle.Fill;
        lblTotalQtyValue.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblTotalQtyValue.ForeColor = Color.FromArgb(33, 37, 41);
        lblTotalQtyValue.Location = new Point(700, 0);
        lblTotalQtyValue.Margin = new Padding(3, 0, 12, 0);
        lblTotalQtyValue.Name = "lblTotalQtyValue";
        lblTotalQtyValue.Size = new Size(156, 38);
        lblTotalQtyValue.TabIndex = 1;
        lblTotalQtyValue.Text = "0.000";
        lblTotalQtyValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTotalCostCaption
        // 
        lblTotalCostCaption.Dock = DockStyle.Fill;
        lblTotalCostCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblTotalCostCaption.ForeColor = Color.FromArgb(14, 82, 52);
        lblTotalCostCaption.Location = new Point(410, 0);
        lblTotalCostCaption.Margin = new Padding(3, 0, 8, 0);
        lblTotalCostCaption.Name = "lblTotalCostCaption";
        lblTotalCostCaption.Size = new Size(275, 38);
        lblTotalCostCaption.TabIndex = 2;
        lblTotalCostCaption.Text = "إجمالي التكلفة:";
        lblTotalCostCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTotalCostValue
        // 
        lblTotalCostValue.Dock = DockStyle.Fill;
        lblTotalCostValue.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblTotalCostValue.ForeColor = Color.FromArgb(33, 37, 41);
        lblTotalCostValue.Location = new Point(243, 0);
        lblTotalCostValue.Margin = new Padding(3, 0, 12, 0);
        lblTotalCostValue.Name = "lblTotalCostValue";
        lblTotalCostValue.Size = new Size(156, 38);
        lblTotalCostValue.TabIndex = 3;
        lblTotalCostValue.Text = "0.00";
        lblTotalCostValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblNote
        // 
        lblNote.BackColor = Color.FromArgb(170, 220, 170);
        tlpFooter.SetColumnSpan(lblNote, 4);
        lblNote.Dock = DockStyle.Fill;
        lblNote.Font = new Font("Tahoma", 9F, FontStyle.Italic);
        lblNote.ForeColor = Color.FromArgb(14, 82, 52);
        lblNote.Location = new Point(3, 38);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(1139, 29);
        lblNote.TabIndex = 5;
        lblNote.Text = "ملاحظة: يُصرف الأقدم أولاً (أو الأقرب صلاحية عند تفعيل FEFO)";
        lblNote.TextAlign = ContentAlignment.MiddleLeft;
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
        tlpRoot.Padding = new Padding(0);
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(1173, 703);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        // RULE-N125 / RULE-N255 (§4.2 LIST): الإرساء من آخر المجموعة إلى أولها —
        // pnlTitle (العنوان) ← gbToolbar («أوامر الشاشة») ← pnlInfo ← الشبكة ← pnlFooter (الإجماليات بلا زر).
        pnlContent.Controls.Add(gbGrid);
        pnlContent.Controls.Add(pnlFooter);
        pnlContent.Controls.Add(pnlInfo);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlTitle);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(1173, 703);
        pnlContent.TabIndex = 0;
        // 
        // frmInventoryFifo
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(1173, 703);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 12F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(1173, 703);
        Name = "frmInventoryFifo";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "طبقات FIFO/FEFO";
        Load += frmInventoryFifo_Load;
        ((System.ComponentModel.ISupportInitialize)dgvLayers).EndInit();
        cmsLayers.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        pnlTitle.ResumeLayout(false);
        pnlInfo.ResumeLayout(false);
        gbInfo.ResumeLayout(false);
        tlpInfo.ResumeLayout(false);
        gbGrid.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        gbTotals.ResumeLayout(false);
        tlpFooter.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    private ToolTip tooltip;
    private ContextMenuStrip cmsLayers;
    private ToolStripMenuItem miClose;
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private Panel pnlTitle;
    private Label lblMode;
    private Panel pnlInfo;
    private GroupBox gbInfo;
    private TableLayoutPanel tlpInfo;
    private Label lblProduct;
    private Label lblWarehouse;
    private Label lblMethodBadge;
    private GroupBox gbGrid;
    private DataGridView dgvLayers;
    private Label lblEmptyState;
    private Panel pnlFooter;
    private GroupBox gbTotals;
    private TableLayoutPanel tlpFooter;
    private Label lblTotalQtyCaption;
    private Label lblTotalQtyValue;
    private Label lblTotalCostCaption;
    private Label lblTotalCostValue;
    private Button btnClose;
    private Label lblNote;

    // حاوية توسيط المحتوى
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
