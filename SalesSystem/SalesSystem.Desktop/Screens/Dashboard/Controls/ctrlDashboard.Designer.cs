namespace SalesSystem.Desktop.Screens.Dashboard.Controls
{
    partial class ctrlDashboard
    {
        private System.ComponentModel.IContainer components = null;

        #region Component Designer generated code

        // ملاحظات المصمّم (RULE-N134 / RULE-N140 / RULE-N145):
        //   • كل عنصر دائم في اللوحة (العنوان · صناديق المجموعة · البطاقات · التسميات · زر التحديث
        //     · جدول «ملخص الأرقام» بخلاياه الـ24 · رسالة الحالة/الانتظار) معلَن هنا بقيم حرفية
        //     مطابقة لثوابت GreenThemeHelper — فلا يظهر عنصر وقت التشغيل فقط، ولا يوجد مرجع لأي
        //     عضو في Helpers/ داخل هذا الملف (RULE-N128).
        //   • ترتيب الإرساء (RULE-N125): يُضاف العنصر المراسٍ Fill أولاً ثم العناصر العلوية من الأسفل
        //     إلى الأعلى، فيُرسي آخر عنصر مُضاف (lblMode) أولاً ويأخذ أعلى الشاشة.
        //   • صف البطاقات الست: شبكة TableLayoutPanel بصف واحد وستة أعمدة متساوية (16.666%) —
        //     بطاقة واحدة لكل عمود بهوامش (6,4,6,4) فالفاصل البصري بين البطاقات 12px بلا تمرير
        //     أفقي وبلا قصّ. وداخل كل بطاقة: حشوة داخلية 10px يميناً/يساراً و10px أعلى، والعنوان
        //     MaximumSize = 174 (العرض الداخلي وقت التشغيل 196−20=176 مع 2px احتياط) فيلتفّ
        //     العنوان الطويل إلى سطرين داخل البطاقة بدل تجاوز حدّها.
        //   • «ملخص الأرقام»: جدول 6 صفوف × 4 أعمدة (28% / 22% / 28% / 22% = 12 زوجاً [بيان | قيمة])
        //     خلاياه الـ24 معلَنة هنا (RULE-N145) وتُملأ وقت التشغيل بالترتيب من FillDetailsTable،
        //     ورسالة الحالة lblDetailsMessage تغطي مكان الجدول عند الانتظار/عدم وجود بيانات.
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip1 = new ToolTip(components);
            lblMode = new Label();
            gbCommands = new GroupBox();
            lblPeriod = new Label();
            btnRefresh = new Button();
            lblWelcome = new Label();
            gbIndicators = new GroupBox();
            tlpCards = new TableLayoutPanel();
            cardSales = new Panel();
            lblSalesSub = new Label();
            cardSalesValue = new Label();
            cardSalesTitle = new Label();
            cardSalesAccent = new Label();
            cardPurchases = new Panel();
            lblPurchasesSub = new Label();
            cardPurchasesValue = new Label();
            cardPurchasesTitle = new Label();
            cardPurchasesAccent = new Label();
            cardCustomers = new Panel();
            lblCustomersSub = new Label();
            cardCustomersValue = new Label();
            cardCustomersTitle = new Label();
            cardCustomersAccent = new Label();
            cardLowStock = new Panel();
            lblStockSub = new Label();
            cardLowStockValue = new Label();
            cardLowStockTitle = new Label();
            cardLowStockAccent = new Label();
            cardReceivables = new Panel();
            cardReceivablesSub = new Label();
            cardReceivablesValue = new Label();
            cardReceivablesTitle = new Label();
            cardReceivablesAccent = new Label();
            cardPayables = new Panel();
            cardPayablesSub = new Label();
            cardPayablesValue = new Label();
            cardPayablesTitle = new Label();
            cardPayablesAccent = new Label();
            gbDetails = new GroupBox();
            tlpDetails = new TableLayoutPanel();
            lblDetailLabel1 = new Label();
            lblDetailValue1 = new Label();
            lblDetailLabel2 = new Label();
            lblDetailValue2 = new Label();
            lblDetailLabel3 = new Label();
            lblDetailValue3 = new Label();
            lblDetailLabel4 = new Label();
            lblDetailValue4 = new Label();
            lblDetailLabel5 = new Label();
            lblDetailValue5 = new Label();
            lblDetailLabel6 = new Label();
            lblDetailValue6 = new Label();
            lblDetailLabel7 = new Label();
            lblDetailValue7 = new Label();
            lblDetailLabel8 = new Label();
            lblDetailValue8 = new Label();
            lblDetailLabel9 = new Label();
            lblDetailValue9 = new Label();
            lblDetailLabel10 = new Label();
            lblDetailValue10 = new Label();
            lblDetailLabel11 = new Label();
            lblDetailValue11 = new Label();
            lblDetailLabel12 = new Label();
            lblDetailValue12 = new Label();
            lblDetailsMessage = new Label();
            lblDataStatus = new Label();
            gbCommands.SuspendLayout();
            gbIndicators.SuspendLayout();
            tlpCards.SuspendLayout();
            cardSales.SuspendLayout();
            cardPurchases.SuspendLayout();
            cardCustomers.SuspendLayout();
            cardLowStock.SuspendLayout();
            cardReceivables.SuspendLayout();
            cardPayables.SuspendLayout();
            gbDetails.SuspendLayout();
            tlpDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblMode
            // 
            lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            lblMode.Dock = DockStyle.Top;
            lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblMode.ForeColor = System.Drawing.Color.White;
            lblMode.Location = new Point(0, 0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1200, 44);
            lblMode.TabIndex = 0;
            lblMode.Text = "ملخص الأداء اليوم";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbCommands
            // 
            gbCommands.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            gbCommands.Controls.Add(lblPeriod);
            gbCommands.Controls.Add(btnRefresh);
            gbCommands.Controls.Add(lblWelcome);
            gbCommands.Dock = DockStyle.Top;
            gbCommands.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbCommands.Location = new Point(0, 44);
            gbCommands.Name = "gbCommands";
            gbCommands.Padding = new Padding(10, 6, 10, 6);
            gbCommands.Size = new Size(1200, 74);
            gbCommands.TabIndex = 1;
            gbCommands.TabStop = false;
            gbCommands.Text = "أوامر اللوحة";
            // 
            // lblPeriod
            // 
            lblPeriod.Dock = DockStyle.Fill;
            lblPeriod.Font = new Font("Tahoma", 9F);
            lblPeriod.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblPeriod.Location = new Point(160, 31);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(692, 37);
            lblPeriod.TabIndex = 0;
            lblPeriod.Text = "الفترة: اليوم — والشهر الجاري";
            lblPeriod.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Left;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.Location = new Point(10, 31);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.Size = new Size(150, 37);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "🔄 تحديث (F5)";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Right;
            lblWelcome.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblWelcome.Location = new Point(852, 31);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Padding = new Padding(8, 0, 8, 0);
            lblWelcome.Size = new Size(338, 37);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "أهلاً";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbIndicators
            // 
            gbIndicators.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            gbIndicators.Controls.Add(tlpCards);
            gbIndicators.Dock = DockStyle.Top;
            gbIndicators.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbIndicators.Location = new Point(0, 118);
            gbIndicators.Name = "gbIndicators";
            gbIndicators.Padding = new Padding(12, 6, 12, 8);
            gbIndicators.Size = new Size(1200, 220);
            gbIndicators.TabIndex = 2;
            gbIndicators.TabStop = false;
            gbIndicators.Text = "مؤشرات اليوم";
            // 
            // tlpCards
            // 
            tlpCards.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            tlpCards.ColumnCount = 6;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
            tlpCards.Controls.Add(cardSales, 0, 0);
            tlpCards.Controls.Add(cardPurchases, 1, 0);
            tlpCards.Controls.Add(cardCustomers, 2, 0);
            tlpCards.Controls.Add(cardLowStock, 3, 0);
            tlpCards.Controls.Add(cardReceivables, 4, 0);
            tlpCards.Controls.Add(cardPayables, 5, 0);
            tlpCards.Dock = DockStyle.Fill;
            tlpCards.Location = new Point(12, 31);
            tlpCards.Margin = new Padding(0);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1176, 181);
            tlpCards.TabIndex = 0;
            // 
            // cardSales
            // 
            cardSales.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            cardSales.Controls.Add(lblSalesSub);
            cardSales.Controls.Add(cardSalesValue);
            cardSales.Controls.Add(cardSalesTitle);
            cardSales.Controls.Add(cardSalesAccent);
            cardSales.Dock = DockStyle.Fill;
            cardSales.Location = new Point(6, 4);
            cardSales.Margin = new Padding(6, 4, 6, 4);
            cardSales.Name = "cardSales";
            cardSales.Size = new Size(184, 173);
            cardSales.TabIndex = 0;
            // 
            // lblSalesSub
            // 
            lblSalesSub.AutoSize = true;
            lblSalesSub.Font = new Font("Tahoma", 9F);
            lblSalesSub.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblSalesSub.Location = new Point(10, 113);
            lblSalesSub.MaximumSize = new Size(174, 0);
            lblSalesSub.Name = "lblSalesSub";
            lblSalesSub.Size = new Size(156, 44);
            lblSalesSub.TabIndex = 2;
            lblSalesSub.Text = "عدد الفواتير اليوم: 0\r\nهذا الشهر: 0.00";
            // 
            // cardSalesValue
            // 
            cardSalesValue.AutoSize = true;
            cardSalesValue.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            cardSalesValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardSalesValue.Location = new Point(10, 66);
            cardSalesValue.MaximumSize = new Size(174, 0);
            cardSalesValue.Name = "cardSalesValue";
            cardSalesValue.Size = new Size(87, 39);
            cardSalesValue.TabIndex = 1;
            cardSalesValue.Text = "0.00";
            // 
            // cardSalesTitle
            // 
            cardSalesTitle.AutoSize = true;
            cardSalesTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            cardSalesTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardSalesTitle.Location = new Point(10, 10);
            cardSalesTitle.MaximumSize = new Size(174, 0);
            cardSalesTitle.Name = "cardSalesTitle";
            cardSalesTitle.Size = new Size(167, 24);
            cardSalesTitle.TabIndex = 0;
            cardSalesTitle.Text = "إجمالي المبيعات";
            // 
            // cardSalesAccent
            // 
            cardSalesAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            cardSalesAccent.Dock = DockStyle.Bottom;
            cardSalesAccent.Location = new Point(0, 169);
            cardSalesAccent.Name = "cardSalesAccent";
            cardSalesAccent.Size = new Size(184, 4);
            cardSalesAccent.TabIndex = 3;
            // 
            // cardPurchases
            // 
            cardPurchases.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            cardPurchases.Controls.Add(lblPurchasesSub);
            cardPurchases.Controls.Add(cardPurchasesValue);
            cardPurchases.Controls.Add(cardPurchasesTitle);
            cardPurchases.Controls.Add(cardPurchasesAccent);
            cardPurchases.Dock = DockStyle.Fill;
            cardPurchases.Location = new Point(202, 4);
            cardPurchases.Margin = new Padding(6, 4, 6, 4);
            cardPurchases.Name = "cardPurchases";
            cardPurchases.Size = new Size(184, 173);
            cardPurchases.TabIndex = 1;
            // 
            // lblPurchasesSub
            // 
            lblPurchasesSub.AutoSize = true;
            lblPurchasesSub.Font = new Font("Tahoma", 9F);
            lblPurchasesSub.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblPurchasesSub.Location = new Point(10, 113);
            lblPurchasesSub.MaximumSize = new Size(174, 0);
            lblPurchasesSub.Name = "lblPurchasesSub";
            lblPurchasesSub.Size = new Size(135, 22);
            lblPurchasesSub.TabIndex = 2;
            lblPurchasesSub.Text = "هذا الشهر: 0.00";
            // 
            // cardPurchasesValue
            // 
            cardPurchasesValue.AutoSize = true;
            cardPurchasesValue.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            cardPurchasesValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardPurchasesValue.Location = new Point(10, 66);
            cardPurchasesValue.MaximumSize = new Size(174, 0);
            cardPurchasesValue.Name = "cardPurchasesValue";
            cardPurchasesValue.Size = new Size(87, 39);
            cardPurchasesValue.TabIndex = 1;
            cardPurchasesValue.Text = "0.00";
            // 
            // cardPurchasesTitle
            // 
            cardPurchasesTitle.AutoSize = true;
            cardPurchasesTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            cardPurchasesTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardPurchasesTitle.Location = new Point(10, 10);
            cardPurchasesTitle.MaximumSize = new Size(174, 0);
            cardPurchasesTitle.Name = "cardPurchasesTitle";
            cardPurchasesTitle.Size = new Size(166, 48);
            cardPurchasesTitle.TabIndex = 0;
            cardPurchasesTitle.Text = "إجمالي المشتريات";
            // 
            // cardPurchasesAccent
            // 
            cardPurchasesAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            cardPurchasesAccent.Dock = DockStyle.Bottom;
            cardPurchasesAccent.Location = new Point(0, 169);
            cardPurchasesAccent.Name = "cardPurchasesAccent";
            cardPurchasesAccent.Size = new Size(184, 4);
            cardPurchasesAccent.TabIndex = 3;
            // 
            // cardCustomers
            // 
            cardCustomers.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            cardCustomers.Controls.Add(lblCustomersSub);
            cardCustomers.Controls.Add(cardCustomersValue);
            cardCustomers.Controls.Add(cardCustomersTitle);
            cardCustomers.Controls.Add(cardCustomersAccent);
            cardCustomers.Dock = DockStyle.Fill;
            cardCustomers.Location = new Point(398, 4);
            cardCustomers.Margin = new Padding(6, 4, 6, 4);
            cardCustomers.Name = "cardCustomers";
            cardCustomers.Size = new Size(184, 173);
            cardCustomers.TabIndex = 2;
            // 
            // lblCustomersSub
            // 
            lblCustomersSub.AutoSize = true;
            lblCustomersSub.Font = new Font("Tahoma", 9F);
            lblCustomersSub.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblCustomersSub.Location = new Point(10, 113);
            lblCustomersSub.MaximumSize = new Size(174, 0);
            lblCustomersSub.Name = "lblCustomersSub";
            lblCustomersSub.Size = new Size(158, 22);
            lblCustomersSub.TabIndex = 2;
            lblCustomersSub.Text = "الموردون النشطون: 0";
            // 
            // cardCustomersValue
            // 
            cardCustomersValue.AutoSize = true;
            cardCustomersValue.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            cardCustomersValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardCustomersValue.Location = new Point(10, 66);
            cardCustomersValue.MaximumSize = new Size(174, 0);
            cardCustomersValue.Name = "cardCustomersValue";
            cardCustomersValue.Size = new Size(37, 39);
            cardCustomersValue.TabIndex = 1;
            cardCustomersValue.Text = "0";
            // 
            // cardCustomersTitle
            // 
            cardCustomersTitle.AutoSize = true;
            cardCustomersTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            cardCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardCustomersTitle.Location = new Point(10, 10);
            cardCustomersTitle.MaximumSize = new Size(174, 0);
            cardCustomersTitle.Name = "cardCustomersTitle";
            cardCustomersTitle.Size = new Size(114, 24);
            cardCustomersTitle.TabIndex = 0;
            cardCustomersTitle.Text = "عدد العملاء";
            // 
            // cardCustomersAccent
            // 
            cardCustomersAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            cardCustomersAccent.Dock = DockStyle.Bottom;
            cardCustomersAccent.Location = new Point(0, 169);
            cardCustomersAccent.Name = "cardCustomersAccent";
            cardCustomersAccent.Size = new Size(184, 4);
            cardCustomersAccent.TabIndex = 3;
            // 
            // cardLowStock
            // 
            cardLowStock.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            cardLowStock.Controls.Add(lblStockSub);
            cardLowStock.Controls.Add(cardLowStockValue);
            cardLowStock.Controls.Add(cardLowStockTitle);
            cardLowStock.Controls.Add(cardLowStockAccent);
            cardLowStock.Dock = DockStyle.Fill;
            cardLowStock.Location = new Point(594, 4);
            cardLowStock.Margin = new Padding(6, 4, 6, 4);
            cardLowStock.Name = "cardLowStock";
            cardLowStock.Size = new Size(184, 173);
            cardLowStock.TabIndex = 3;
            // 
            // lblStockSub
            // 
            lblStockSub.AutoSize = true;
            lblStockSub.Font = new Font("Tahoma", 9F);
            lblStockSub.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblStockSub.Location = new Point(10, 113);
            lblStockSub.MaximumSize = new Size(174, 0);
            lblStockSub.Name = "lblStockSub";
            lblStockSub.Size = new Size(149, 22);
            lblStockSub.TabIndex = 2;
            lblStockSub.Text = "إجمالي الأصناف: 0";
            // 
            // cardLowStockValue
            // 
            cardLowStockValue.AutoSize = true;
            cardLowStockValue.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            cardLowStockValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardLowStockValue.Location = new Point(10, 66);
            cardLowStockValue.MaximumSize = new Size(174, 0);
            cardLowStockValue.Name = "cardLowStockValue";
            cardLowStockValue.Size = new Size(37, 39);
            cardLowStockValue.TabIndex = 1;
            cardLowStockValue.Text = "0";
            // 
            // cardLowStockTitle
            // 
            cardLowStockTitle.AutoSize = true;
            cardLowStockTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            cardLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardLowStockTitle.Location = new Point(10, 10);
            cardLowStockTitle.MaximumSize = new Size(174, 0);
            cardLowStockTitle.Name = "cardLowStockTitle";
            cardLowStockTitle.Size = new Size(156, 24);
            cardLowStockTitle.TabIndex = 0;
            cardLowStockTitle.Text = "مخزون منخفض";
            // 
            // cardLowStockAccent
            // 
            cardLowStockAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            cardLowStockAccent.Dock = DockStyle.Bottom;
            cardLowStockAccent.Location = new Point(0, 169);
            cardLowStockAccent.Name = "cardLowStockAccent";
            cardLowStockAccent.Size = new Size(184, 4);
            cardLowStockAccent.TabIndex = 3;
            // 
            // cardReceivables
            // 
            cardReceivables.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            cardReceivables.Controls.Add(cardReceivablesSub);
            cardReceivables.Controls.Add(cardReceivablesValue);
            cardReceivables.Controls.Add(cardReceivablesTitle);
            cardReceivables.Controls.Add(cardReceivablesAccent);
            cardReceivables.Dock = DockStyle.Fill;
            cardReceivables.Location = new Point(790, 4);
            cardReceivables.Margin = new Padding(6, 4, 6, 4);
            cardReceivables.Name = "cardReceivables";
            cardReceivables.Size = new Size(184, 173);
            cardReceivables.TabIndex = 4;
            // 
            // cardReceivablesSub
            // 
            cardReceivablesSub.AutoSize = true;
            cardReceivablesSub.Font = new Font("Tahoma", 9F);
            cardReceivablesSub.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            cardReceivablesSub.Location = new Point(10, 113);
            cardReceivablesSub.MaximumSize = new Size(174, 0);
            cardReceivablesSub.Name = "cardReceivablesSub";
            cardReceivablesSub.Size = new Size(114, 44);
            cardReceivablesSub.TabIndex = 2;
            cardReceivablesSub.Text = "أرصدة العملاء المدينة";
            // 
            // cardReceivablesValue
            // 
            cardReceivablesValue.AutoSize = true;
            cardReceivablesValue.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            cardReceivablesValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardReceivablesValue.Location = new Point(10, 66);
            cardReceivablesValue.MaximumSize = new Size(174, 0);
            cardReceivablesValue.Name = "cardReceivablesValue";
            cardReceivablesValue.Size = new Size(87, 39);
            cardReceivablesValue.TabIndex = 1;
            cardReceivablesValue.Text = "0.00";
            // 
            // cardReceivablesTitle
            // 
            cardReceivablesTitle.AutoSize = true;
            cardReceivablesTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            cardReceivablesTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardReceivablesTitle.Location = new Point(10, 10);
            cardReceivablesTitle.MaximumSize = new Size(174, 0);
            cardReceivablesTitle.Name = "cardReceivablesTitle";
            cardReceivablesTitle.Size = new Size(162, 48);
            cardReceivablesTitle.TabIndex = 0;
            cardReceivablesTitle.Text = "المستحق لنا (عملاء)";
            // 
            // cardReceivablesAccent
            // 
            cardReceivablesAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            cardReceivablesAccent.Dock = DockStyle.Bottom;
            cardReceivablesAccent.Location = new Point(0, 169);
            cardReceivablesAccent.Name = "cardReceivablesAccent";
            cardReceivablesAccent.Size = new Size(184, 4);
            cardReceivablesAccent.TabIndex = 3;
            // 
            // cardPayables
            // 
            cardPayables.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            cardPayables.Controls.Add(cardPayablesSub);
            cardPayables.Controls.Add(cardPayablesValue);
            cardPayables.Controls.Add(cardPayablesTitle);
            cardPayables.Controls.Add(cardPayablesAccent);
            cardPayables.Dock = DockStyle.Fill;
            cardPayables.Location = new Point(986, 4);
            cardPayables.Margin = new Padding(6, 4, 6, 4);
            cardPayables.Name = "cardPayables";
            cardPayables.Size = new Size(184, 173);
            cardPayables.TabIndex = 5;
            // 
            // cardPayablesSub
            // 
            cardPayablesSub.AutoSize = true;
            cardPayablesSub.Font = new Font("Tahoma", 9F);
            cardPayablesSub.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            cardPayablesSub.Location = new Point(10, 113);
            cardPayablesSub.MaximumSize = new Size(174, 0);
            cardPayablesSub.Name = "cardPayablesSub";
            cardPayablesSub.Size = new Size(127, 44);
            cardPayablesSub.TabIndex = 2;
            cardPayablesSub.Text = "أرصدة الموردين الدائنة";
            // 
            // cardPayablesValue
            // 
            cardPayablesValue.AutoSize = true;
            cardPayablesValue.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            cardPayablesValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardPayablesValue.Location = new Point(10, 66);
            cardPayablesValue.MaximumSize = new Size(174, 0);
            cardPayablesValue.Name = "cardPayablesValue";
            cardPayablesValue.Size = new Size(87, 39);
            cardPayablesValue.TabIndex = 1;
            cardPayablesValue.Text = "0.00";
            // 
            // cardPayablesTitle
            // 
            cardPayablesTitle.AutoSize = true;
            cardPayablesTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            cardPayablesTitle.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            cardPayablesTitle.Location = new Point(10, 10);
            cardPayablesTitle.MaximumSize = new Size(174, 0);
            cardPayablesTitle.Name = "cardPayablesTitle";
            cardPayablesTitle.Size = new Size(162, 48);
            cardPayablesTitle.TabIndex = 0;
            cardPayablesTitle.Text = "المستحق لهم (موردون)";
            // 
            // cardPayablesAccent
            // 
            cardPayablesAccent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
            cardPayablesAccent.Dock = DockStyle.Bottom;
            cardPayablesAccent.Location = new Point(0, 169);
            cardPayablesAccent.Name = "cardPayablesAccent";
            cardPayablesAccent.Size = new Size(184, 4);
            cardPayablesAccent.TabIndex = 3;
            // 
            // gbDetails
            // 
            gbDetails.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            gbDetails.Controls.Add(tlpDetails);
            gbDetails.Controls.Add(lblDetailsMessage);
            gbDetails.Controls.Add(lblDataStatus);
            gbDetails.Dock = DockStyle.Fill;
            gbDetails.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbDetails.Location = new Point(0, 338);
            gbDetails.Name = "gbDetails";
            gbDetails.Padding = new Padding(14, 10, 14, 10);
            gbDetails.Size = new Size(1200, 222);
            gbDetails.TabIndex = 3;
            gbDetails.TabStop = false;
            gbDetails.Text = "ملخص الأرقام";
            // 
            // tlpDetails
            // 
            tlpDetails.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            tlpDetails.ColumnCount = 4;
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpDetails.Controls.Add(lblDetailLabel1, 0, 0);
            tlpDetails.Controls.Add(lblDetailValue1, 1, 0);
            tlpDetails.Controls.Add(lblDetailLabel2, 2, 0);
            tlpDetails.Controls.Add(lblDetailValue2, 3, 0);
            tlpDetails.Controls.Add(lblDetailLabel3, 0, 1);
            tlpDetails.Controls.Add(lblDetailValue3, 1, 1);
            tlpDetails.Controls.Add(lblDetailLabel4, 2, 1);
            tlpDetails.Controls.Add(lblDetailValue4, 3, 1);
            tlpDetails.Controls.Add(lblDetailLabel5, 0, 2);
            tlpDetails.Controls.Add(lblDetailValue5, 1, 2);
            tlpDetails.Controls.Add(lblDetailLabel6, 2, 2);
            tlpDetails.Controls.Add(lblDetailValue6, 3, 2);
            tlpDetails.Controls.Add(lblDetailLabel7, 0, 3);
            tlpDetails.Controls.Add(lblDetailValue7, 1, 3);
            tlpDetails.Controls.Add(lblDetailLabel8, 2, 3);
            tlpDetails.Controls.Add(lblDetailValue8, 3, 3);
            tlpDetails.Controls.Add(lblDetailLabel9, 0, 4);
            tlpDetails.Controls.Add(lblDetailValue9, 1, 4);
            tlpDetails.Controls.Add(lblDetailLabel10, 2, 4);
            tlpDetails.Controls.Add(lblDetailValue10, 3, 4);
            tlpDetails.Controls.Add(lblDetailLabel11, 0, 5);
            tlpDetails.Controls.Add(lblDetailValue11, 1, 5);
            tlpDetails.Controls.Add(lblDetailLabel12, 2, 5);
            tlpDetails.Controls.Add(lblDetailValue12, 3, 5);
            tlpDetails.Dock = DockStyle.Fill;
            tlpDetails.Location = new Point(14, 35);
            tlpDetails.Margin = new Padding(0);
            tlpDetails.Name = "tlpDetails";
            tlpDetails.RowCount = 6;
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666F));
            tlpDetails.Size = new Size(1172, 149);
            tlpDetails.TabIndex = 0;
            // 
            // lblDetailLabel1
            // 
            lblDetailLabel1.Dock = DockStyle.Fill;
            lblDetailLabel1.Font = new Font("Tahoma", 10F);
            lblDetailLabel1.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel1.Location = new Point(2, 0);
            lblDetailLabel1.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel1.Name = "lblDetailLabel1";
            lblDetailLabel1.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel1.Size = new Size(324, 24);
            lblDetailLabel1.TabIndex = 0;
            lblDetailLabel1.Text = "مبيعات اليوم";
            lblDetailLabel1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue1
            // 
            lblDetailValue1.Dock = DockStyle.Fill;
            lblDetailValue1.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue1.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue1.Location = new Point(330, 0);
            lblDetailValue1.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue1.Name = "lblDetailValue1";
            lblDetailValue1.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue1.Size = new Size(254, 24);
            lblDetailValue1.TabIndex = 1;
            lblDetailValue1.Text = "—";
            lblDetailValue1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel2
            // 
            lblDetailLabel2.Dock = DockStyle.Fill;
            lblDetailLabel2.Font = new Font("Tahoma", 10F);
            lblDetailLabel2.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel2.Location = new Point(588, 0);
            lblDetailLabel2.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel2.Name = "lblDetailLabel2";
            lblDetailLabel2.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel2.Size = new Size(324, 24);
            lblDetailLabel2.TabIndex = 2;
            lblDetailLabel2.Text = "عدد فواتير اليوم";
            lblDetailLabel2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue2
            // 
            lblDetailValue2.Dock = DockStyle.Fill;
            lblDetailValue2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue2.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue2.Location = new Point(916, 0);
            lblDetailValue2.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue2.Name = "lblDetailValue2";
            lblDetailValue2.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue2.Size = new Size(254, 24);
            lblDetailValue2.TabIndex = 3;
            lblDetailValue2.Text = "—";
            lblDetailValue2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel3
            // 
            lblDetailLabel3.Dock = DockStyle.Fill;
            lblDetailLabel3.Font = new Font("Tahoma", 10F);
            lblDetailLabel3.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel3.Location = new Point(2, 25);
            lblDetailLabel3.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel3.Name = "lblDetailLabel3";
            lblDetailLabel3.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel3.Size = new Size(324, 24);
            lblDetailLabel3.TabIndex = 4;
            lblDetailLabel3.Text = "مبيعات الشهر";
            lblDetailLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue3
            // 
            lblDetailValue3.Dock = DockStyle.Fill;
            lblDetailValue3.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue3.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue3.Location = new Point(330, 25);
            lblDetailValue3.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue3.Name = "lblDetailValue3";
            lblDetailValue3.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue3.Size = new Size(254, 24);
            lblDetailValue3.TabIndex = 5;
            lblDetailValue3.Text = "—";
            lblDetailValue3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel4
            // 
            lblDetailLabel4.Dock = DockStyle.Fill;
            lblDetailLabel4.Font = new Font("Tahoma", 10F);
            lblDetailLabel4.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel4.Location = new Point(588, 25);
            lblDetailLabel4.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel4.Name = "lblDetailLabel4";
            lblDetailLabel4.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel4.Size = new Size(324, 24);
            lblDetailLabel4.TabIndex = 6;
            lblDetailLabel4.Text = "مشتريات اليوم";
            lblDetailLabel4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue4
            // 
            lblDetailValue4.Dock = DockStyle.Fill;
            lblDetailValue4.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue4.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue4.Location = new Point(916, 25);
            lblDetailValue4.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue4.Name = "lblDetailValue4";
            lblDetailValue4.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue4.Size = new Size(254, 24);
            lblDetailValue4.TabIndex = 7;
            lblDetailValue4.Text = "—";
            lblDetailValue4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel5
            // 
            lblDetailLabel5.Dock = DockStyle.Fill;
            lblDetailLabel5.Font = new Font("Tahoma", 10F);
            lblDetailLabel5.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel5.Location = new Point(2, 50);
            lblDetailLabel5.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel5.Name = "lblDetailLabel5";
            lblDetailLabel5.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel5.Size = new Size(324, 24);
            lblDetailLabel5.TabIndex = 8;
            lblDetailLabel5.Text = "مشتريات الشهر";
            lblDetailLabel5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue5
            // 
            lblDetailValue5.Dock = DockStyle.Fill;
            lblDetailValue5.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue5.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue5.Location = new Point(330, 50);
            lblDetailValue5.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue5.Name = "lblDetailValue5";
            lblDetailValue5.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue5.Size = new Size(254, 24);
            lblDetailValue5.TabIndex = 9;
            lblDetailValue5.Text = "—";
            lblDetailValue5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel6
            // 
            lblDetailLabel6.Dock = DockStyle.Fill;
            lblDetailLabel6.Font = new Font("Tahoma", 10F);
            lblDetailLabel6.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel6.Location = new Point(588, 50);
            lblDetailLabel6.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel6.Name = "lblDetailLabel6";
            lblDetailLabel6.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel6.Size = new Size(324, 24);
            lblDetailLabel6.TabIndex = 10;
            lblDetailLabel6.Text = "مستحقات لنا (عملاء)";
            lblDetailLabel6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue6
            // 
            lblDetailValue6.Dock = DockStyle.Fill;
            lblDetailValue6.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue6.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue6.Location = new Point(916, 50);
            lblDetailValue6.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue6.Name = "lblDetailValue6";
            lblDetailValue6.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue6.Size = new Size(254, 24);
            lblDetailValue6.TabIndex = 11;
            lblDetailValue6.Text = "—";
            lblDetailValue6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel7
            // 
            lblDetailLabel7.Dock = DockStyle.Fill;
            lblDetailLabel7.Font = new Font("Tahoma", 10F);
            lblDetailLabel7.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel7.Location = new Point(2, 74);
            lblDetailLabel7.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel7.Name = "lblDetailLabel7";
            lblDetailLabel7.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel7.Size = new Size(324, 24);
            lblDetailLabel7.TabIndex = 12;
            lblDetailLabel7.Text = "مستحقات علينا (موردون)";
            lblDetailLabel7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue7
            // 
            lblDetailValue7.Dock = DockStyle.Fill;
            lblDetailValue7.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue7.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue7.Location = new Point(330, 74);
            lblDetailValue7.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue7.Name = "lblDetailValue7";
            lblDetailValue7.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue7.Size = new Size(254, 24);
            lblDetailValue7.TabIndex = 13;
            lblDetailValue7.Text = "—";
            lblDetailValue7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel8
            // 
            lblDetailLabel8.Dock = DockStyle.Fill;
            lblDetailLabel8.Font = new Font("Tahoma", 10F);
            lblDetailLabel8.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel8.Location = new Point(588, 74);
            lblDetailLabel8.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel8.Name = "lblDetailLabel8";
            lblDetailLabel8.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel8.Size = new Size(324, 24);
            lblDetailLabel8.TabIndex = 14;
            lblDetailLabel8.Text = "العملاء النشطون";
            lblDetailLabel8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue8
            // 
            lblDetailValue8.Dock = DockStyle.Fill;
            lblDetailValue8.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue8.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue8.Location = new Point(916, 74);
            lblDetailValue8.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue8.Name = "lblDetailValue8";
            lblDetailValue8.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue8.Size = new Size(254, 24);
            lblDetailValue8.TabIndex = 15;
            lblDetailValue8.Text = "—";
            lblDetailValue8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel9
            // 
            lblDetailLabel9.Dock = DockStyle.Fill;
            lblDetailLabel9.Font = new Font("Tahoma", 10F);
            lblDetailLabel9.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel9.Location = new Point(2, 99);
            lblDetailLabel9.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel9.Name = "lblDetailLabel9";
            lblDetailLabel9.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel9.Size = new Size(324, 24);
            lblDetailLabel9.TabIndex = 16;
            lblDetailLabel9.Text = "الموردون النشطون";
            lblDetailLabel9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue9
            // 
            lblDetailValue9.Dock = DockStyle.Fill;
            lblDetailValue9.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue9.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue9.Location = new Point(330, 99);
            lblDetailValue9.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue9.Name = "lblDetailValue9";
            lblDetailValue9.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue9.Size = new Size(254, 24);
            lblDetailValue9.TabIndex = 17;
            lblDetailValue9.Text = "—";
            lblDetailValue9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel10
            // 
            lblDetailLabel10.Dock = DockStyle.Fill;
            lblDetailLabel10.Font = new Font("Tahoma", 10F);
            lblDetailLabel10.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel10.Location = new Point(588, 99);
            lblDetailLabel10.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel10.Name = "lblDetailLabel10";
            lblDetailLabel10.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel10.Size = new Size(324, 24);
            lblDetailLabel10.TabIndex = 18;
            lblDetailLabel10.Text = "إجمالي الأصناف";
            lblDetailLabel10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue10
            // 
            lblDetailValue10.Dock = DockStyle.Fill;
            lblDetailValue10.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue10.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue10.Location = new Point(916, 99);
            lblDetailValue10.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue10.Name = "lblDetailValue10";
            lblDetailValue10.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue10.Size = new Size(254, 24);
            lblDetailValue10.TabIndex = 19;
            lblDetailValue10.Text = "—";
            lblDetailValue10.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel11
            // 
            lblDetailLabel11.Dock = DockStyle.Fill;
            lblDetailLabel11.Font = new Font("Tahoma", 10F);
            lblDetailLabel11.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel11.Location = new Point(2, 124);
            lblDetailLabel11.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel11.Name = "lblDetailLabel11";
            lblDetailLabel11.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel11.Size = new Size(324, 24);
            lblDetailLabel11.TabIndex = 20;
            lblDetailLabel11.Text = "أصناف بمخزون منخفض";
            lblDetailLabel11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue11
            // 
            lblDetailValue11.Dock = DockStyle.Fill;
            lblDetailValue11.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue11.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue11.Location = new Point(330, 124);
            lblDetailValue11.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue11.Name = "lblDetailValue11";
            lblDetailValue11.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue11.Size = new Size(254, 24);
            lblDetailValue11.TabIndex = 21;
            lblDetailValue11.Text = "—";
            lblDetailValue11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailLabel12
            // 
            // الخانة الأخيرة الزائدة: تبقى فارغة وتُفرَّغ وقت التشغيل (RULE-N145).
            lblDetailLabel12.Dock = DockStyle.Fill;
            lblDetailLabel12.Font = new Font("Tahoma", 10F);
            lblDetailLabel12.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailLabel12.Location = new Point(588, 124);
            lblDetailLabel12.Margin = new Padding(2, 0, 2, 0);
            lblDetailLabel12.Name = "lblDetailLabel12";
            lblDetailLabel12.Padding = new Padding(6, 0, 6, 0);
            lblDetailLabel12.Size = new Size(324, 24);
            lblDetailLabel12.TabIndex = 22;
            lblDetailLabel12.Text = "";
            lblDetailLabel12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailValue12
            // 
            lblDetailValue12.Dock = DockStyle.Fill;
            lblDetailValue12.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblDetailValue12.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            lblDetailValue12.Location = new Point(916, 124);
            lblDetailValue12.Margin = new Padding(2, 0, 2, 0);
            lblDetailValue12.Name = "lblDetailValue12";
            lblDetailValue12.Padding = new Padding(6, 0, 6, 0);
            lblDetailValue12.Size = new Size(254, 24);
            lblDetailValue12.TabIndex = 23;
            lblDetailValue12.Text = "";
            lblDetailValue12.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailsMessage
            // 
            lblDetailsMessage.Dock = DockStyle.Fill;
            lblDetailsMessage.Font = new Font("Tahoma", 11F);
            lblDetailsMessage.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDetailsMessage.Location = new Point(14, 35);
            lblDetailsMessage.Name = "lblDetailsMessage";
            lblDetailsMessage.Padding = new Padding(12, 8, 12, 8);
            lblDetailsMessage.Size = new Size(1172, 149);
            lblDetailsMessage.TabIndex = 2;
            lblDetailsMessage.Text = "جارٍ تحميل بيانات اللوحة…";
            lblDetailsMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblDetailsMessage.Visible = false;
            // 
            // lblDataStatus
            // 
            lblDataStatus.Dock = DockStyle.Bottom;
            lblDataStatus.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblDataStatus.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
            lblDataStatus.Location = new Point(14, 184);
            lblDataStatus.Name = "lblDataStatus";
            lblDataStatus.Size = new Size(1172, 28);
            lblDataStatus.TabIndex = 1;
            lblDataStatus.Text = "جارٍ التحميل…";
            lblDataStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ctrlDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
            Controls.Add(gbDetails);
            Controls.Add(gbIndicators);
            Controls.Add(gbCommands);
            Controls.Add(lblMode);
            Font = new Font("Tahoma", 10F);
            Name = "ctrlDashboard";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1200, 560);
            gbCommands.ResumeLayout(false);
            gbCommands.PerformLayout();
            gbIndicators.ResumeLayout(false);
            gbIndicators.PerformLayout();
            tlpCards.ResumeLayout(false);
            cardSales.ResumeLayout(false);
            cardSales.PerformLayout();
            cardPurchases.ResumeLayout(false);
            cardPurchases.PerformLayout();
            cardCustomers.ResumeLayout(false);
            cardCustomers.PerformLayout();
            cardLowStock.ResumeLayout(false);
            cardLowStock.PerformLayout();
            cardReceivables.ResumeLayout(false);
            cardReceivables.PerformLayout();
            cardPayables.ResumeLayout(false);
            cardPayables.PerformLayout();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            tlpDetails.ResumeLayout(false);
            tlpDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1;
        private Label lblMode;

        private GroupBox gbCommands;
        private Label lblPeriod;
        private Button btnRefresh;
        private Label lblWelcome;

        private GroupBox gbIndicators;
        private TableLayoutPanel tlpCards;

        private Panel cardSales;
        private Label cardSalesAccent;
        private Label cardSalesTitle;
        private Label cardSalesValue;
        private Label lblSalesSub;

        private Panel cardPurchases;
        private Label cardPurchasesAccent;
        private Label cardPurchasesTitle;
        private Label cardPurchasesValue;
        private Label lblPurchasesSub;

        private Panel cardCustomers;
        private Label cardCustomersAccent;
        private Label cardCustomersTitle;
        private Label cardCustomersValue;
        private Label lblCustomersSub;

        private Panel cardLowStock;
        private Label cardLowStockAccent;
        private Label cardLowStockTitle;
        private Label cardLowStockValue;
        private Label lblStockSub;

        private Panel cardReceivables;
        private Label cardReceivablesAccent;
        private Label cardReceivablesTitle;
        private Label cardReceivablesValue;
        private Label cardReceivablesSub;

        private Panel cardPayables;
        private Label cardPayablesAccent;
        private Label cardPayablesTitle;
        private Label cardPayablesValue;
        private Label cardPayablesSub;

        private GroupBox gbDetails;
        private TableLayoutPanel tlpDetails;
        private Label lblDetailsMessage;
        private Label lblDataStatus;

        private Label lblDetailLabel1;
        private Label lblDetailValue1;
        private Label lblDetailLabel2;
        private Label lblDetailValue2;
        private Label lblDetailLabel3;
        private Label lblDetailValue3;
        private Label lblDetailLabel4;
        private Label lblDetailValue4;
        private Label lblDetailLabel5;
        private Label lblDetailValue5;
        private Label lblDetailLabel6;
        private Label lblDetailValue6;
        private Label lblDetailLabel7;
        private Label lblDetailValue7;
        private Label lblDetailLabel8;
        private Label lblDetailValue8;
        private Label lblDetailLabel9;
        private Label lblDetailValue9;
        private Label lblDetailLabel10;
        private Label lblDetailValue10;
        private Label lblDetailLabel11;
        private Label lblDetailValue11;
        private Label lblDetailLabel12;
        private Label lblDetailValue12;
    }
}
