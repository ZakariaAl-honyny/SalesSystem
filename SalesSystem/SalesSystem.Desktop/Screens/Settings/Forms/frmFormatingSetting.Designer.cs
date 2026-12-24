namespace SalesSystem.Desktop.Screens.Settings.Forms;

partial class frmFormatingSetting
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlHeader = new Panel();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        gbNumbers = new GroupBox();
        lblMoneyDecimals = new Label();
        cmbMoneyDecimals = new ComboBox();
        lblQuantityDecimals = new Label();
        cmbQuantityDecimals = new ComboBox();
        lblNumberDecimals = new Label();
        cmbNumberDecimals = new ComboBox();
        lblPercentDecimals = new Label();
        cmbPercentDecimals = new ComboBox();
        lblThousandsSeparator = new Label();
        pnlThousandsOptions = new Panel();
        rdoThousandsYes = new RadioButton();
        rdoThousandsNo = new RadioButton();
        lblArabicIndicDigits = new Label();
        pnlArabicDigitsOptions = new Panel();
        rdoArabicYes = new RadioButton();
        rdoArabicNo = new RadioButton();
        lblDecimalSeparator = new Label();
        cmbDecimalSeparator = new ComboBox();
        gbDates = new GroupBox();
        lblDateShortPattern = new Label();
        cmbDateShortPattern = new ComboBox();
        lblDateDayMonthYearPattern = new Label();
        cmbDateDayMonthYearPattern = new ComboBox();
        lblDateLongPattern = new Label();
        cmbDateLongPattern = new ComboBox();
        lblDateHint = new Label();
        gbPreview = new GroupBox();
        pnlPreviewScroll = new Panel();
        lblPreviewMoneyCaption = new Label();
        lblPreviewMoney = new Label();
        lblPreviewQuantityCaption = new Label();
        lblPreviewQuantity = new Label();
        lblPreviewNumberCaption = new Label();
        lblPreviewNumber = new Label();
        lblPreviewPercentCaption = new Label();
        lblPreviewPercent = new Label();
        lblPreviewDateShortCaption = new Label();
        lblPreviewDateShort = new Label();
        lblPreviewDateDMYCaption = new Label();
        lblPreviewDateDMY = new Label();
        lblPreviewDateLongCaption = new Label();
        lblPreviewDateLong = new Label();
        lblPreviewSample = new Label();
        lblValidation = new Label();
        pnlSummary = new Panel();
        lblSummary = new Label();
        pnlFooter = new Panel();
        lblFooterHint = new Label();
        btnReset = new Button();
        btnClose = new Button();
        toolTip = new ToolTip(components);
        btnSave = new Button();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlHeader.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        gbNumbers.SuspendLayout();
        pnlThousandsOptions.SuspendLayout();
        pnlArabicDigitsOptions.SuspendLayout();
        gbDates.SuspendLayout();
        gbPreview.SuspendLayout();
        pnlPreviewScroll.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlFooter.SuspendLayout();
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
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1180, 56);
        pnlHeader.TabIndex = 0;
        // 
        // lblMode
        // 
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Tahoma", 12F, FontStyle.Bold);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1180, 56);
        lblMode.TabIndex = 0;
        lblMode.Text = "إعدادات التنسيق محفوظة";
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
        gbToolbar.Size = new Size(1180, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnReset);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1168, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // gbNumbers
        // 
        gbNumbers.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbNumbers.Controls.Add(lblMoneyDecimals);
        gbNumbers.Controls.Add(cmbMoneyDecimals);
        gbNumbers.Controls.Add(lblQuantityDecimals);
        gbNumbers.Controls.Add(cmbQuantityDecimals);
        gbNumbers.Controls.Add(lblNumberDecimals);
        gbNumbers.Controls.Add(cmbNumberDecimals);
        gbNumbers.Controls.Add(lblPercentDecimals);
        gbNumbers.Controls.Add(cmbPercentDecimals);
        gbNumbers.Controls.Add(lblThousandsSeparator);
        gbNumbers.Controls.Add(pnlThousandsOptions);
        gbNumbers.Controls.Add(lblArabicIndicDigits);
        gbNumbers.Controls.Add(pnlArabicDigitsOptions);
        gbNumbers.Controls.Add(lblDecimalSeparator);
        gbNumbers.Controls.Add(cmbDecimalSeparator);
        gbNumbers.Dock = DockStyle.Top;
        gbNumbers.Font = new Font("Tahoma", 10F);
        gbNumbers.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbNumbers.Location = new Point(0, 139);
        gbNumbers.Name = "gbNumbers";
        gbNumbers.Padding = new Padding(8);
        gbNumbers.Size = new Size(1180, 200);
        gbNumbers.TabIndex = 2;
        gbNumbers.TabStop = false;
        gbNumbers.Text = "المبالغ والأرقام";
        // 
        // lblMoneyDecimals
        // 
        lblMoneyDecimals.AutoSize = true;
        lblMoneyDecimals.Location = new Point(1051, 38);
        lblMoneyDecimals.Name = "lblMoneyDecimals";
        lblMoneyDecimals.Size = new Size(113, 24);
        lblMoneyDecimals.TabIndex = 0;
        lblMoneyDecimals.Text = "منازل المبالغ";
        // 
        // cmbMoneyDecimals
        // 
        cmbMoneyDecimals.BackColor = System.Drawing.Color.White;
        cmbMoneyDecimals.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMoneyDecimals.FlatStyle = FlatStyle.Flat;
        cmbMoneyDecimals.Font = new Font("Tahoma", 10F);
        cmbMoneyDecimals.Location = new Point(893, 34);
        cmbMoneyDecimals.Name = "cmbMoneyDecimals";
        cmbMoneyDecimals.Size = new Size(150, 32);
        cmbMoneyDecimals.TabIndex = 1;
        cmbMoneyDecimals.SelectedIndexChanged += Value_Changed;
        // 
        // lblQuantityDecimals
        // 
        lblQuantityDecimals.AutoSize = true;
        lblQuantityDecimals.Location = new Point(763, 38);
        lblQuantityDecimals.Name = "lblQuantityDecimals";
        lblQuantityDecimals.Size = new Size(122, 24);
        lblQuantityDecimals.TabIndex = 2;
        lblQuantityDecimals.Text = "منازل الكميات";
        // 
        // cmbQuantityDecimals
        // 
        cmbQuantityDecimals.BackColor = System.Drawing.Color.White;
        cmbQuantityDecimals.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbQuantityDecimals.FlatStyle = FlatStyle.Flat;
        cmbQuantityDecimals.Font = new Font("Tahoma", 10F);
        cmbQuantityDecimals.Location = new Point(605, 34);
        cmbQuantityDecimals.Name = "cmbQuantityDecimals";
        cmbQuantityDecimals.Size = new Size(150, 32);
        cmbQuantityDecimals.TabIndex = 3;
        cmbQuantityDecimals.SelectedIndexChanged += Value_Changed;
        // 
        // lblNumberDecimals
        // 
        lblNumberDecimals.AutoSize = true;
        lblNumberDecimals.Location = new Point(484, 38);
        lblNumberDecimals.Name = "lblNumberDecimals";
        lblNumberDecimals.Size = new Size(113, 24);
        lblNumberDecimals.TabIndex = 4;
        lblNumberDecimals.Text = "منازل الأعداد";
        // 
        // cmbNumberDecimals
        // 
        cmbNumberDecimals.BackColor = System.Drawing.Color.White;
        cmbNumberDecimals.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbNumberDecimals.FlatStyle = FlatStyle.Flat;
        cmbNumberDecimals.Font = new Font("Tahoma", 10F);
        cmbNumberDecimals.Location = new Point(326, 34);
        cmbNumberDecimals.Name = "cmbNumberDecimals";
        cmbNumberDecimals.Size = new Size(150, 32);
        cmbNumberDecimals.TabIndex = 5;
        cmbNumberDecimals.SelectedIndexChanged += Value_Changed;
        // 
        // lblPercentDecimals
        // 
        lblPercentDecimals.AutoSize = true;
        lblPercentDecimals.Location = new Point(201, 38);
        lblPercentDecimals.Name = "lblPercentDecimals";
        lblPercentDecimals.Size = new Size(117, 24);
        lblPercentDecimals.TabIndex = 6;
        lblPercentDecimals.Text = "منازل النسب";
        // 
        // cmbPercentDecimals
        // 
        cmbPercentDecimals.BackColor = System.Drawing.Color.White;
        cmbPercentDecimals.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPercentDecimals.FlatStyle = FlatStyle.Flat;
        cmbPercentDecimals.Font = new Font("Tahoma", 10F);
        cmbPercentDecimals.Location = new Point(43, 34);
        cmbPercentDecimals.Name = "cmbPercentDecimals";
        cmbPercentDecimals.Size = new Size(150, 32);
        cmbPercentDecimals.TabIndex = 7;
        cmbPercentDecimals.SelectedIndexChanged += Value_Changed;
        // 
        // lblThousandsSeparator
        // 
        lblThousandsSeparator.AutoSize = true;
        lblThousandsSeparator.Location = new Point(1044, 90);
        lblThousandsSeparator.Name = "lblThousandsSeparator";
        lblThousandsSeparator.Size = new Size(105, 24);
        lblThousandsSeparator.TabIndex = 8;
        lblThousandsSeparator.Text = "فاصل الآلاف";
        // 
        // pnlThousandsOptions
        // 
        pnlThousandsOptions.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlThousandsOptions.Controls.Add(rdoThousandsYes);
        pnlThousandsOptions.Controls.Add(rdoThousandsNo);
        pnlThousandsOptions.Location = new Point(736, 86);
        pnlThousandsOptions.Name = "pnlThousandsOptions";
        pnlThousandsOptions.Size = new Size(300, 36);
        pnlThousandsOptions.TabIndex = 9;
        // 
        // rdoThousandsYes
        // 
        rdoThousandsYes.AutoSize = true;
        rdoThousandsYes.Checked = true;
        rdoThousandsYes.Font = new Font("Tahoma", 10F);
        rdoThousandsYes.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rdoThousandsYes.Location = new Point(220, 6);
        rdoThousandsYes.Name = "rdoThousandsYes";
        rdoThousandsYes.Size = new Size(65, 28);
        rdoThousandsYes.TabIndex = 0;
        rdoThousandsYes.TabStop = true;
        rdoThousandsYes.Text = "نعم";
        rdoThousandsYes.CheckedChanged += Value_Changed;
        // 
        // rdoThousandsNo
        // 
        rdoThousandsNo.AutoSize = true;
        rdoThousandsNo.Font = new Font("Tahoma", 10F);
        rdoThousandsNo.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rdoThousandsNo.Location = new Point(140, 6);
        rdoThousandsNo.Name = "rdoThousandsNo";
        rdoThousandsNo.Size = new Size(47, 28);
        rdoThousandsNo.TabIndex = 1;
        rdoThousandsNo.TabStop = true;
        rdoThousandsNo.Text = "لا";
        rdoThousandsNo.CheckedChanged += Value_Changed;
        // 
        // lblArabicIndicDigits
        // 
        lblArabicIndicDigits.AutoSize = true;
        lblArabicIndicDigits.Location = new Point(476, 90);
        lblArabicIndicDigits.Name = "lblArabicIndicDigits";
        lblArabicIndicDigits.Size = new Size(230, 24);
        lblArabicIndicDigits.TabIndex = 10;
        lblArabicIndicDigits.Text = "أرقام عربية (٠١٢٣٤٥٦٧٨٩)";
        // 
        // pnlArabicDigitsOptions
        // 
        pnlArabicDigitsOptions.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlArabicDigitsOptions.Controls.Add(rdoArabicYes);
        pnlArabicDigitsOptions.Controls.Add(rdoArabicNo);
        pnlArabicDigitsOptions.Location = new Point(168, 86);
        pnlArabicDigitsOptions.Name = "pnlArabicDigitsOptions";
        pnlArabicDigitsOptions.Size = new Size(300, 36);
        pnlArabicDigitsOptions.TabIndex = 11;
        // 
        // rdoArabicYes
        // 
        rdoArabicYes.AutoSize = true;
        rdoArabicYes.Font = new Font("Tahoma", 10F);
        rdoArabicYes.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rdoArabicYes.Location = new Point(220, 6);
        rdoArabicYes.Name = "rdoArabicYes";
        rdoArabicYes.Size = new Size(65, 28);
        rdoArabicYes.TabIndex = 0;
        rdoArabicYes.TabStop = true;
        rdoArabicYes.Text = "نعم";
        rdoArabicYes.CheckedChanged += Value_Changed;
        // 
        // rdoArabicNo
        // 
        rdoArabicNo.AutoSize = true;
        rdoArabicNo.Checked = true;
        rdoArabicNo.Font = new Font("Tahoma", 10F);
        rdoArabicNo.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        rdoArabicNo.Location = new Point(140, 6);
        rdoArabicNo.Name = "rdoArabicNo";
        rdoArabicNo.Size = new Size(47, 28);
        rdoArabicNo.TabIndex = 1;
        rdoArabicNo.TabStop = true;
        rdoArabicNo.Text = "لا";
        rdoArabicNo.CheckedChanged += Value_Changed;
        // 
        // lblDecimalSeparator
        // 
        lblDecimalSeparator.AutoSize = true;
        lblDecimalSeparator.Location = new Point(1044, 142);
        lblDecimalSeparator.Name = "lblDecimalSeparator";
        lblDecimalSeparator.Size = new Size(110, 24);
        lblDecimalSeparator.TabIndex = 12;
        lblDecimalSeparator.Text = "فاصل الكسر";
        // 
        // cmbDecimalSeparator
        // 
        cmbDecimalSeparator.BackColor = System.Drawing.Color.White;
        cmbDecimalSeparator.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDecimalSeparator.FlatStyle = FlatStyle.Flat;
        cmbDecimalSeparator.Font = new Font("Tahoma", 10F);
        cmbDecimalSeparator.Location = new Point(776, 138);
        cmbDecimalSeparator.Name = "cmbDecimalSeparator";
        cmbDecimalSeparator.Size = new Size(260, 32);
        cmbDecimalSeparator.TabIndex = 13;
        cmbDecimalSeparator.SelectedIndexChanged += Value_Changed;
        // 
        // gbDates
        // 
        gbDates.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbDates.Controls.Add(lblDateShortPattern);
        gbDates.Controls.Add(cmbDateShortPattern);
        gbDates.Controls.Add(lblDateDayMonthYearPattern);
        gbDates.Controls.Add(cmbDateDayMonthYearPattern);
        gbDates.Controls.Add(lblDateLongPattern);
        gbDates.Controls.Add(cmbDateLongPattern);
        gbDates.Controls.Add(lblDateHint);
        gbDates.Dock = DockStyle.Top;
        gbDates.Font = new Font("Tahoma", 10F);
        gbDates.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbDates.Location = new Point(0, 339);
        gbDates.Name = "gbDates";
        gbDates.Padding = new Padding(8);
        gbDates.Size = new Size(1180, 132);
        gbDates.TabIndex = 3;
        gbDates.TabStop = false;
        gbDates.Text = "التواريخ";
        // 
        // lblDateShortPattern
        // 
        lblDateShortPattern.AutoSize = true;
        lblDateShortPattern.Location = new Point(1034, 38);
        lblDateShortPattern.Name = "lblDateShortPattern";
        lblDateShortPattern.Size = new Size(118, 24);
        lblDateShortPattern.TabIndex = 0;
        lblDateShortPattern.Text = "التاريخ القصير";
        // 
        // cmbDateShortPattern
        // 
        cmbDateShortPattern.BackColor = System.Drawing.Color.White;
        cmbDateShortPattern.FlatStyle = FlatStyle.Flat;
        cmbDateShortPattern.Font = new Font("Tahoma", 10F);
        cmbDateShortPattern.Location = new Point(806, 34);
        cmbDateShortPattern.Name = "cmbDateShortPattern";
        cmbDateShortPattern.Size = new Size(220, 32);
        cmbDateShortPattern.TabIndex = 1;
        cmbDateShortPattern.SelectedIndexChanged += Value_Changed;
        cmbDateShortPattern.TextChanged += Value_Changed;
        // 
        // lblDateDayMonthYearPattern
        // 
        lblDateDayMonthYearPattern.AutoSize = true;
        lblDateDayMonthYearPattern.Location = new Point(678, 38);
        lblDateDayMonthYearPattern.Name = "lblDateDayMonthYearPattern";
        lblDateDayMonthYearPattern.Size = new Size(130, 24);
        lblDateDayMonthYearPattern.TabIndex = 2;
        lblDateDayMonthYearPattern.Text = "يوم/شهر/سنة";
        // 
        // cmbDateDayMonthYearPattern
        // 
        cmbDateDayMonthYearPattern.BackColor = System.Drawing.Color.White;
        cmbDateDayMonthYearPattern.FlatStyle = FlatStyle.Flat;
        cmbDateDayMonthYearPattern.Font = new Font("Tahoma", 10F);
        cmbDateDayMonthYearPattern.Location = new Point(450, 34);
        cmbDateDayMonthYearPattern.Name = "cmbDateDayMonthYearPattern";
        cmbDateDayMonthYearPattern.Size = new Size(220, 32);
        cmbDateDayMonthYearPattern.TabIndex = 3;
        cmbDateDayMonthYearPattern.SelectedIndexChanged += Value_Changed;
        cmbDateDayMonthYearPattern.TextChanged += Value_Changed;
        // 
        // lblDateLongPattern
        // 
        lblDateLongPattern.AutoSize = true;
        lblDateLongPattern.Location = new Point(302, 38);
        lblDateLongPattern.Name = "lblDateLongPattern";
        lblDateLongPattern.Size = new Size(122, 24);
        lblDateLongPattern.TabIndex = 4;
        lblDateLongPattern.Text = "التاريخ والوقت";
        // 
        // cmbDateLongPattern
        // 
        cmbDateLongPattern.BackColor = System.Drawing.Color.White;
        cmbDateLongPattern.FlatStyle = FlatStyle.Flat;
        cmbDateLongPattern.Font = new Font("Tahoma", 10F);
        cmbDateLongPattern.Location = new Point(74, 34);
        cmbDateLongPattern.Name = "cmbDateLongPattern";
        cmbDateLongPattern.Size = new Size(220, 32);
        cmbDateLongPattern.TabIndex = 5;
        cmbDateLongPattern.SelectedIndexChanged += Value_Changed;
        cmbDateLongPattern.TextChanged += Value_Changed;
        // 
        // lblDateHint
        // 
        lblDateHint.Font = new Font("Tahoma", 9F);
        lblDateHint.Location = new Point(10, 78);
        lblDateHint.Name = "lblDateHint";
        lblDateHint.Size = new Size(1160, 26);
        lblDateHint.TabIndex = 6;
        lblDateHint.Text = "أمثلة مقبولة: …";
        lblDateHint.TextAlign = ContentAlignment.MiddleRight;
        // 
        // gbPreview
        // 
        gbPreview.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbPreview.Controls.Add(pnlPreviewScroll);
        gbPreview.Dock = DockStyle.Fill;
        gbPreview.Font = new Font("Tahoma", 10F);
        gbPreview.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbPreview.Location = new Point(0, 471);
        gbPreview.Name = "gbPreview";
        gbPreview.Padding = new Padding(8);
        gbPreview.Size = new Size(1180, 364);
        gbPreview.TabIndex = 4;
        gbPreview.TabStop = false;
        gbPreview.Text = "معاينة فورية";
        // 
        // pnlPreviewScroll
        // 
        pnlPreviewScroll.AutoScroll = true;
        pnlPreviewScroll.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlPreviewScroll.Controls.Add(lblPreviewMoneyCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewMoney);
        pnlPreviewScroll.Controls.Add(lblPreviewQuantityCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewQuantity);
        pnlPreviewScroll.Controls.Add(lblPreviewNumberCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewNumber);
        pnlPreviewScroll.Controls.Add(lblPreviewPercentCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewPercent);
        pnlPreviewScroll.Controls.Add(lblPreviewDateShortCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewDateShort);
        pnlPreviewScroll.Controls.Add(lblPreviewDateDMYCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewDateDMY);
        pnlPreviewScroll.Controls.Add(lblPreviewDateLongCaption);
        pnlPreviewScroll.Controls.Add(lblPreviewDateLong);
        pnlPreviewScroll.Controls.Add(lblPreviewSample);
        pnlPreviewScroll.Controls.Add(lblValidation);
        pnlPreviewScroll.Dock = DockStyle.Fill;
        pnlPreviewScroll.Location = new Point(8, 33);
        pnlPreviewScroll.Name = "pnlPreviewScroll";
        pnlPreviewScroll.Size = new Size(1164, 323);
        pnlPreviewScroll.TabIndex = 0;
        // 
        // lblPreviewMoneyCaption
        // 
        lblPreviewMoneyCaption.AutoSize = true;
        lblPreviewMoneyCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewMoneyCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewMoneyCaption.Location = new Point(1000, 14);
        lblPreviewMoneyCaption.Name = "lblPreviewMoneyCaption";
        lblPreviewMoneyCaption.Size = new Size(73, 24);
        lblPreviewMoneyCaption.TabIndex = 0;
        lblPreviewMoneyCaption.Text = "المبلغ:";
        // 
        // lblPreviewMoney
        // 
        lblPreviewMoney.AutoSize = true;
        lblPreviewMoney.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewMoney.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewMoney.Location = new Point(640, 14);
        lblPreviewMoney.Name = "lblPreviewMoney";
        lblPreviewMoney.Size = new Size(28, 24);
        lblPreviewMoney.TabIndex = 1;
        lblPreviewMoney.Text = "—";
        // 
        // lblPreviewQuantityCaption
        // 
        lblPreviewQuantityCaption.AutoSize = true;
        lblPreviewQuantityCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewQuantityCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewQuantityCaption.Location = new Point(1000, 48);
        lblPreviewQuantityCaption.Name = "lblPreviewQuantityCaption";
        lblPreviewQuantityCaption.Size = new Size(76, 24);
        lblPreviewQuantityCaption.TabIndex = 2;
        lblPreviewQuantityCaption.Text = "الكمية:";
        // 
        // lblPreviewQuantity
        // 
        lblPreviewQuantity.AutoSize = true;
        lblPreviewQuantity.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewQuantity.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewQuantity.Location = new Point(640, 48);
        lblPreviewQuantity.Name = "lblPreviewQuantity";
        lblPreviewQuantity.Size = new Size(28, 24);
        lblPreviewQuantity.TabIndex = 3;
        lblPreviewQuantity.Text = "—";
        // 
        // lblPreviewNumberCaption
        // 
        lblPreviewNumberCaption.AutoSize = true;
        lblPreviewNumberCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewNumberCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewNumberCaption.Location = new Point(1000, 82);
        lblPreviewNumberCaption.Name = "lblPreviewNumberCaption";
        lblPreviewNumberCaption.Size = new Size(65, 24);
        lblPreviewNumberCaption.TabIndex = 4;
        lblPreviewNumberCaption.Text = "العدد:";
        // 
        // lblPreviewNumber
        // 
        lblPreviewNumber.AutoSize = true;
        lblPreviewNumber.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewNumber.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewNumber.Location = new Point(640, 82);
        lblPreviewNumber.Name = "lblPreviewNumber";
        lblPreviewNumber.Size = new Size(28, 24);
        lblPreviewNumber.TabIndex = 5;
        lblPreviewNumber.Text = "—";
        // 
        // lblPreviewPercentCaption
        // 
        lblPreviewPercentCaption.AutoSize = true;
        lblPreviewPercentCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewPercentCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewPercentCaption.Location = new Point(1000, 116);
        lblPreviewPercentCaption.Name = "lblPreviewPercentCaption";
        lblPreviewPercentCaption.Size = new Size(82, 24);
        lblPreviewPercentCaption.TabIndex = 6;
        lblPreviewPercentCaption.Text = "النسبة:";
        // 
        // lblPreviewPercent
        // 
        lblPreviewPercent.AutoSize = true;
        lblPreviewPercent.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewPercent.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewPercent.Location = new Point(640, 116);
        lblPreviewPercent.Name = "lblPreviewPercent";
        lblPreviewPercent.Size = new Size(28, 24);
        lblPreviewPercent.TabIndex = 7;
        lblPreviewPercent.Text = "—";
        // 
        // lblPreviewDateShortCaption
        // 
        lblPreviewDateShortCaption.AutoSize = true;
        lblPreviewDateShortCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewDateShortCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewDateShortCaption.Location = new Point(1000, 150);
        lblPreviewDateShortCaption.Name = "lblPreviewDateShortCaption";
        lblPreviewDateShortCaption.Size = new Size(145, 24);
        lblPreviewDateShortCaption.TabIndex = 8;
        lblPreviewDateShortCaption.Text = "التاريخ القصير:";
        // 
        // lblPreviewDateShort
        // 
        lblPreviewDateShort.AutoSize = true;
        lblPreviewDateShort.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewDateShort.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewDateShort.Location = new Point(640, 150);
        lblPreviewDateShort.Name = "lblPreviewDateShort";
        lblPreviewDateShort.Size = new Size(28, 24);
        lblPreviewDateShort.TabIndex = 9;
        lblPreviewDateShort.Text = "—";
        // 
        // lblPreviewDateDMYCaption
        // 
        lblPreviewDateDMYCaption.AutoSize = true;
        lblPreviewDateDMYCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewDateDMYCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewDateDMYCaption.Location = new Point(1000, 184);
        lblPreviewDateDMYCaption.Name = "lblPreviewDateDMYCaption";
        lblPreviewDateDMYCaption.Size = new Size(160, 24);
        lblPreviewDateDMYCaption.TabIndex = 10;
        lblPreviewDateDMYCaption.Text = "يوم/شهر/سنة:";
        // 
        // lblPreviewDateDMY
        // 
        lblPreviewDateDMY.AutoSize = true;
        lblPreviewDateDMY.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewDateDMY.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewDateDMY.Location = new Point(640, 184);
        lblPreviewDateDMY.Name = "lblPreviewDateDMY";
        lblPreviewDateDMY.Size = new Size(28, 24);
        lblPreviewDateDMY.TabIndex = 11;
        lblPreviewDateDMY.Text = "—";
        // 
        // lblPreviewDateLongCaption
        // 
        lblPreviewDateLongCaption.AutoSize = true;
        lblPreviewDateLongCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewDateLongCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewDateLongCaption.Location = new Point(1000, 218);
        lblPreviewDateLongCaption.Name = "lblPreviewDateLongCaption";
        lblPreviewDateLongCaption.Size = new Size(150, 24);
        lblPreviewDateLongCaption.TabIndex = 12;
        lblPreviewDateLongCaption.Text = "التاريخ والوقت:";
        // 
        // lblPreviewDateLong
        // 
        lblPreviewDateLong.AutoSize = true;
        lblPreviewDateLong.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblPreviewDateLong.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewDateLong.Location = new Point(640, 218);
        lblPreviewDateLong.Name = "lblPreviewDateLong";
        lblPreviewDateLong.Size = new Size(28, 24);
        lblPreviewDateLong.TabIndex = 13;
        lblPreviewDateLong.Text = "—";
        // 
        // lblPreviewSample
        // 
        lblPreviewSample.Font = new Font("Tahoma", 9F);
        lblPreviewSample.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblPreviewSample.Location = new Point(10, 254);
        lblPreviewSample.Name = "lblPreviewSample";
        lblPreviewSample.Size = new Size(1140, 26);
        lblPreviewSample.TabIndex = 14;
        lblPreviewSample.Text = "العيّنة: 1234567.891 · والتاريخ 2026-11-14 15:30";
        lblPreviewSample.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblValidation
        // 
        lblValidation.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblValidation.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(53), Convert.ToInt32(69));
        lblValidation.Location = new Point(10, 286);
        lblValidation.Name = "lblValidation";
        lblValidation.Size = new Size(1140, 28);
        lblValidation.TabIndex = 15;
        lblValidation.TextAlign = ContentAlignment.MiddleRight;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 835);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1180, 42);
        pnlSummary.TabIndex = 5;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblSummary.Location = new Point(0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1180, 42);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "عدد الإعدادات: 10 · المعدّلة: 0";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFooter.Controls.Add(lblFooterHint);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 877);
        pnlFooter.Margin = new Padding(0);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(1180, 60);
        pnlFooter.TabIndex = 6;
        // 
        // lblFooterHint
        // 
        lblFooterHint.Dock = DockStyle.Fill;
        lblFooterHint.Font = new Font("Tahoma", 9F);
        lblFooterHint.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblFooterHint.Location = new Point(0, 0);
        lblFooterHint.Name = "lblFooterHint";
        lblFooterHint.Padding = new Padding(16, 0, 0, 0);
        lblFooterHint.Size = new Size(1180, 60);
        lblFooterHint.TabIndex = 0;
        lblFooterHint.Text = "اضبط القيم ثم راقب المعاينة الفورية — لا يُطبَّق شيء على الشاشات قبل «حفظ وتطبيق».";
        lblFooterHint.TextAlign = ContentAlignment.MiddleRight;
        // 
        // btnReset
        // 
        btnReset.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnReset.Cursor = Cursors.Hand;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnReset.ForeColor = System.Drawing.Color.White;
        btnReset.Location = new Point(159, 11);
        btnReset.Margin = new Padding(0, 0, 8, 0);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(187, 38);
        btnReset.TabIndex = 1;
        btnReset.Text = "↺ استعادة الافتراضي";
        toolTip.SetToolTip(btnReset, "إعادة كل إعدادات التنسيق إلى قيمها الافتراضية بعد تأكيد");
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;
        // 
        // btnClose
        // 
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(31, 11);
        btnClose.Margin = new Padding(0);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(120, 38);
        btnClose.TabIndex = 2;
        btnClose.Text = "✖ إغلاق";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة بلا حفظ (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // btnSave
        // 
        btnSave.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnSave.ForeColor = System.Drawing.Color.White;
        btnSave.Location = new Point(354, 11);
        btnSave.Margin = new Padding(0, 0, 8, 0);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(150, 38);
        btnSave.TabIndex = 0;
        btnSave.Text = "💾 حفظ وتطبيق";
        toolTip.SetToolTip(btnSave, "حفظ إعدادات التنسيق وتطبيقها على النظام كله (Enter)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1180F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.Controls.Add(pnlContent, 1, 0);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Margin = new Padding(0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.Padding = new Padding(0);
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(1180, 937);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(gbPreview);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFooter);
        pnlContent.Controls.Add(gbDates);
        pnlContent.Controls.Add(gbNumbers);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlHeader);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(1180, 937);
        pnlContent.TabIndex = 0;
        // 
        // frmFormatingSetting
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        ClientSize = new Size(1180, 937);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(1120, 863);
        Name = "frmFormatingSetting";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "إعدادات التنسيق";
        Load += frmFormatingSetting_Load;
        FormClosing += frmFormatingSetting_FormClosing;
        pnlHeader.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        gbNumbers.ResumeLayout(false);
        gbNumbers.PerformLayout();
        pnlThousandsOptions.ResumeLayout(false);
        pnlThousandsOptions.PerformLayout();
        pnlArabicDigitsOptions.ResumeLayout(false);
        pnlArabicDigitsOptions.PerformLayout();
        gbDates.ResumeLayout(false);
        gbDates.PerformLayout();
        gbPreview.ResumeLayout(false);
        pnlPreviewScroll.ResumeLayout(false);
        pnlPreviewScroll.PerformLayout();
        pnlSummary.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.GroupBox gbNumbers;
    private System.Windows.Forms.Label lblMoneyDecimals;
    private System.Windows.Forms.ComboBox cmbMoneyDecimals;
    private System.Windows.Forms.Label lblQuantityDecimals;
    private System.Windows.Forms.ComboBox cmbQuantityDecimals;
    private System.Windows.Forms.Label lblNumberDecimals;
    private System.Windows.Forms.ComboBox cmbNumberDecimals;
    private System.Windows.Forms.Label lblPercentDecimals;
    private System.Windows.Forms.ComboBox cmbPercentDecimals;
    private System.Windows.Forms.Label lblThousandsSeparator;
    private System.Windows.Forms.Panel pnlThousandsOptions;
    private System.Windows.Forms.RadioButton rdoThousandsYes;
    private System.Windows.Forms.RadioButton rdoThousandsNo;
    private System.Windows.Forms.Label lblArabicIndicDigits;
    private System.Windows.Forms.Panel pnlArabicDigitsOptions;
    private System.Windows.Forms.RadioButton rdoArabicYes;
    private System.Windows.Forms.RadioButton rdoArabicNo;
    private System.Windows.Forms.Label lblDecimalSeparator;
    private System.Windows.Forms.ComboBox cmbDecimalSeparator;
    private System.Windows.Forms.GroupBox gbDates;
    private System.Windows.Forms.Label lblDateShortPattern;
    private System.Windows.Forms.ComboBox cmbDateShortPattern;
    private System.Windows.Forms.Label lblDateDayMonthYearPattern;
    private System.Windows.Forms.ComboBox cmbDateDayMonthYearPattern;
    private System.Windows.Forms.Label lblDateLongPattern;
    private System.Windows.Forms.ComboBox cmbDateLongPattern;
    private System.Windows.Forms.Label lblDateHint;
    private System.Windows.Forms.GroupBox gbPreview;
    private System.Windows.Forms.Panel pnlPreviewScroll;
    private System.Windows.Forms.Label lblPreviewMoneyCaption;
    private System.Windows.Forms.Label lblPreviewMoney;
    private System.Windows.Forms.Label lblPreviewQuantityCaption;
    private System.Windows.Forms.Label lblPreviewQuantity;
    private System.Windows.Forms.Label lblPreviewNumberCaption;
    private System.Windows.Forms.Label lblPreviewNumber;
    private System.Windows.Forms.Label lblPreviewPercentCaption;
    private System.Windows.Forms.Label lblPreviewPercent;
    private System.Windows.Forms.Label lblPreviewDateShortCaption;
    private System.Windows.Forms.Label lblPreviewDateShort;
    private System.Windows.Forms.Label lblPreviewDateDMYCaption;
    private System.Windows.Forms.Label lblPreviewDateDMY;
    private System.Windows.Forms.Label lblPreviewDateLongCaption;
    private System.Windows.Forms.Label lblPreviewDateLong;
    private System.Windows.Forms.Label lblPreviewSample;
    private System.Windows.Forms.Label lblValidation;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Label lblFooterHint;
    private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.ToolTip toolTip;
    private Button btnSave;
    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
}
